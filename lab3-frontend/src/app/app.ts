import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms'; 

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrls: ['./app.css']
})
export class App {
  certId: string = '';
  status: string = 'idle'; 
  score: number = 0;
  gas: number = 0;
  errorMsg: string = '';

  async verify() {
    this.status = 'loading';
    this.errorMsg = '';

    try {
      const response = await fetch('http://localhost:5000/api/check', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ certificateId: this.certId })
      });

      if (!response.ok) throw new Error('Server offline');

      const data = await response.json();
      
      this.status = data.status;
      this.score = data.score;
      this.gas = data.gasUsed;

    } catch (e) {
      this.status = 'error';
      this.errorMsg = 'Could not connect to Backend (Lab3_Backend). Is it running?';
    }
  }
}