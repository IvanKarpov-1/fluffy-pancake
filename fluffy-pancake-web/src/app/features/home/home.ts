import { Component } from '@angular/core';
import { FramesSection } from './frames-section/frames-section';

@Component({
  imports: [FramesSection],
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home {}
