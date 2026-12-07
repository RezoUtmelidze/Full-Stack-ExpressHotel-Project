import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { HeaderComponent } from '../../Components/header/header.component';

@Component({
  selector: 'app-about-page',
  standalone: true,
  imports: [HeaderComponent, RouterLink],
  templateUrl: './about-page.html',
  styleUrl: './about-page.scss',
})
export class AboutPageComponent {}
