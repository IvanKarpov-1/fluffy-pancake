import { Component, input } from '@angular/core';
import { DatePipe } from '@angular/common';
import { PostWriting } from '../../data-access/posts.models';

@Component({
  imports: [DatePipe],
  selector: 'app-writing-card',
  templateUrl: './writing-card.html',
})
export class WritingCard {
  readonly post = input.required<PostWriting>();
}
