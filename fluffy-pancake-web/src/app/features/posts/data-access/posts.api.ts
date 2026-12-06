import { inject, Injectable, PLATFORM_ID } from '@angular/core';
import { isPlatformServer } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { FeedQuery, Post } from './posts.models';

/**
 * Posts are live data, so they're fetched in the browser only: during prerender/SSR the resource
 * stays idle (no API is reachable at build time, and a build-time snapshot would be stale anyway).
 * Both methods must be called in an injection context (e.g. a component field initializer).
 */
@Injectable({
  providedIn: 'root',
})
export class PostsApi {
  private readonly onServer = isPlatformServer(inject(PLATFORM_ID));

  feed(query: () => FeedQuery) {
    return httpResource<Post[]>(() =>
      this.onServer ? undefined : { url: '/api/posts', params: toParams(query()) },
    );
  }

  byNumber(number: () => number | undefined) {
    return httpResource<Post>(() => {
      const n = number();
      return this.onServer || n === undefined ? undefined : `/api/posts/${n}`;
    });
  }
}

function toParams({ kind, skip, take }: FeedQuery): Record<string, string | number> {
  return {
    ...(kind && { kind }),
    ...(skip !== undefined && { skip }),
    ...(take !== undefined && { take }),
  };
}
