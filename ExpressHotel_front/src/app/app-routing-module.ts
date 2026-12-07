import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AboutPageComponent } from './Pages/about-page/about-page';
import { ContactPageComponent } from './Pages/contact-page/contact-page';
import { ConfirmEmailPageComponent } from './Pages/confirm-email-page/confirm-email-page';
import { authGuard } from './core/Guards/auth-guard';
import { guestGuard } from './core/Guards/guest-guard';
import { roleGuard } from './core/Guards/role-guard';
import { LoginPageComponent } from './Pages/login-page/login-page';
import { MainPageComponent } from './Pages/main-page/main-page';
import { ManagePageComponent } from './Pages/manage-page/manage-page';
import { RegisterPageComponent } from './Pages/register-page/register-page';
import { ReservationsPageComponent } from './Pages/reservations-page/reservations-page';

const routes: Routes = [
  { path: '', component: MainPageComponent, canActivate: [authGuard] },
  { path: 'login', component: LoginPageComponent, canActivate: [guestGuard] },
  { path: 'login/register', component: RegisterPageComponent, canActivate: [guestGuard] },
  { path: 'register', component: RegisterPageComponent, canActivate: [guestGuard] },
  { path: 'reservations', component: ReservationsPageComponent, canActivate: [authGuard] },
  { path: 'confirm-email', component: ConfirmEmailPageComponent },
  {
    path: 'manage',
    component: ManagePageComponent,
    canActivate: [authGuard, roleGuard],
    data: { roles: ['admin', 'manager'] },
  },
  { path: 'about', component: AboutPageComponent },
  { path: 'contact', component: ContactPageComponent },
  { path: '**', redirectTo: '' },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
