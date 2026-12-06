/** Mirrors the API's polymorphic PostResponse. `kind` is the JSON discriminator. */
export type PostKind = Post['kind'];

interface PostBase {
  id: string;
  number: number;
  title: string;
  description: string | null;
  createdAt: string;
  updatedAt: string | null;
}

export interface PostWriting extends PostBase {
  kind: 'writing';
  content: string;
  readingTimeMinutes: number;
}

export interface PostPhotograph extends PostBase {
  kind: 'photograph';
  imagePath: string;
  takenAt: string | null;
  location: string | null;
}

/** Discriminated union: narrow with `post.kind`. Add a new kind here and in post-card. */
export type Post = PostWriting | PostPhotograph;

export interface FeedQuery {
  kind?: PostKind;
  skip?: number;
  take?: number;
}
