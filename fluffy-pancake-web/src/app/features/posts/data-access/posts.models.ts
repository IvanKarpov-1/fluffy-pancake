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

/** One stored size of a photo. */
export interface PhotoVariant {
  url: string;
  width: number;
  height: number;
}

/**
 * Public versions of a photo. `width`/`height` are the original's (as displayed): use them for the aspect ratio.
 * `thumbnail` is a centre crop, so its aspect ratio can differ from `display`.
 */
export interface Photo {
  id: string;
  width: number;
  height: number;
  display: PhotoVariant;
  thumbnail: PhotoVariant;
}

export interface PostPhotograph extends PostBase {
  kind: 'photograph';
  image: Photo;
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
