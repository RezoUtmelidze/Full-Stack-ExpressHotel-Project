import { NgIf } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HeaderComponent } from '../../Components/header/header.component';

@Component({
  selector: 'app-contact-page',
  standalone: true,
  imports: [FormsModule, HeaderComponent, NgIf],
  templateUrl: './contact-page.html',
  styleUrl: './contact-page.scss',
})
export class ContactPageComponent {
  name = '';
  email = '';
  message = '';
  sent = false;
  sentName = '';

  sendMessage(): void {
    if (!this.name.trim() || !this.email.trim() || !this.message.trim()) {
      return;
    }
    this.sentName = this.name.trim();
    this.sent = true;
    this.name = '';
    this.email = '';
    this.message = '';
  }
}
