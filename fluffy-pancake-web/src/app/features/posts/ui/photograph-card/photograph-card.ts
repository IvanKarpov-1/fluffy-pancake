import { Component, input } from '@angular/core';
import { DatePipe, NgOptimizedImage } from '@angular/common';
import { PostPhotograph } from '../../data-access/posts.models';

@Component({
  imports: [DatePipe, NgOptimizedImage],
  selector: 'app-photograph-card',
  templateUrl: './photograph-card.html',
})
export class PhotographCard {
  readonly post = input.required<PostPhotograph>();
}
