import { Component, input } from '@angular/core';
import { Post } from '../../data-access/posts.models';
import { WritingCard } from '../writing-card/writing-card';
import { PhotographCard } from '../photograph-card/photograph-card';

/** Picks the right card for a post's kind. The only place that needs to know every kind. */
@Component({
  imports: [WritingCard, PhotographCard],
  selector: 'app-post-card',
  templateUrl: './post-card.html',
})
export class PostCard {
  readonly post = input.required<Post>();
}
