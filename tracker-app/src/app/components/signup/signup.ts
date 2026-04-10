import { Component, OnInit } from '@angular/core';
import { FormGroup, FormBuilder, ReactiveFormsModule, FormControl, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { UserService } from '../../services/users.service';
import { UserResponse } from '../../models/userResponse';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-signup',
  imports: [ReactiveFormsModule, RouterLink, CommonModule],
  templateUrl: './signup.html',
  styleUrls: ['./signup.css'],
  standalone: true
})
export class Signup implements OnInit {

  signupForm: FormGroup;
  public token: string = "";
  public isLogin: boolean = false;
  public isLoading: boolean = false;
  public hasErrors: boolean = false;
  public errorMessage: string = "";

  constructor(
    private readonly formBuilder: FormBuilder,
    private readonly router: Router,
    private readonly userService: UserService
  ) {

    this.signupForm = this.formBuilder.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      confirmPassword: ['', [Validators.required, Validators.minLength(6)]]
    });

  }

  ngOnInit(): void {
    console.log("url..." + this.router.url);

    if (this.router.url.endsWith("login")) {
      this.isLogin = true;
    }
    
  }

  isValidForm(): boolean {

    if (this.signupForm.invalid) {
      this.hasErrors = true;

      if (this.signupForm.get('email')?.hasError('required')) {
        this.errorMessage = "Email is required";
        return false;
      }
      if (this.signupForm.get('email')?.hasError('email')) {
        this.errorMessage = "Invalid email format";
        return false;
      }
      if (this.signupForm.get('password')?.hasError('required')) {
        this.errorMessage = "Password is required";
        return false;
      }
      if (this.signupForm.get('password')?.hasError('minlength')) {
        this.errorMessage = "Password must be at least 6 characters long";
        return false;
      }

      if (!this.isLogin) {
        if (this.signupForm.get('confirmPassword')?.hasError('required')) {
          this.errorMessage = "Confirm password is required";
          return false;
        }

        if (this.signupForm.get('confirmPassword')?.hasError('minlength')) {
          this.errorMessage = "Confirm password must be at least 6 characters long";
          return false;
        }
      }
    }

    return true;
  }


  submit(){       

    if (!this.isValidForm()) {
      return;
    }

    if ((!this.isLogin) &&
      (this.signupForm.get('password')?.value != this.signupForm.get('confirmPassword')?.value)) {
        this.hasErrors = true;
        this.errorMessage = "Passwords do not match";
      return;
    }

    this.hasErrors = false;
    this.isLoading = !this.isLoading;

    const thisUser = {
      id: crypto.randomUUID(),
      email: this.signupForm.get('email')?.value,
      password: this.signupForm.get('password')?.value
    };

    const jsonString: string = JSON.stringify(thisUser);
    console.log('to signup...name:' + jsonString);


    if (this.isLogin) {      
      this.userService.signin(thisUser).subscribe({
        next: (data) => this.postSubmit(data),
        error: (err) => this.errorMessage = err
      });
    }
    else {      
      this.userService.signup(thisUser).subscribe({
        next: (data) => this.postSubmit(data),
        error: (err) => this.errorMessage = err
      });
    }

    this.hasErrors = true;
    this.isLoading = !this.isLoading;

  }

  postSubmit(userResponse: UserResponse) {
    if (userResponse) {
      this.token = userResponse.token;
      console.log("Successfully logged in...");      

      this.router.navigate(['/invoice-list']);
    } else {
      console.log("Something went wrong...");
    }
  }


}
