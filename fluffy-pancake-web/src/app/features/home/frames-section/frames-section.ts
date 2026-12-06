import { Component, inject, linkedSignal, signal } from '@angular/core';
import { PostCard } from '../../posts/ui/post-card/post-card';
import { SelectButton } from 'primeng/selectbutton';
import { PostsApi } from '../../posts/data-access/posts.api';
import { PlaceholderCard } from '../../posts/ui/placeholder-card/placeholder-card';
import { Post, PostKind } from '../../posts/data-access/posts.models';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [
    PostCard,
    SelectButton,
    PlaceholderCard,
    FormsModule,
  ],
  selector: 'app-frames-section',
  templateUrl: './frames-section.html',
})
export class FramesSection {
  private readonly api = inject(PostsApi);

  protected kindOptions: { label: string, value: PostKind | null }[] = [
    { label: 'All', value: null },
    { label: 'Photograph', value: 'photograph' },
    { label: 'Writing', value: 'writing' },
  ]
  protected readonly placeholders = Array(8);

  private kind = signal<PostKind | null>(null);
  private take: number = 8;

  protected readonly posts = this.api.feed(() => ({ kind: this.kind() ?? undefined, take: this.take }));

  protected readonly visiblePosts = linkedSignal<Post[] | undefined, Post[] | undefined>({
    source: () => (this.posts.hasValue() ? this.posts.value() : undefined),
    computation: (current, previous) => current ?? previous?.value
  })
}
