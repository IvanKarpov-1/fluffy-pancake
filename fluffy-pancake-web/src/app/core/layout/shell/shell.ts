import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Menubar, MenubarPassThrough } from 'primeng/menubar';
import { MenuItem } from 'primeng/api';
import { ScrollTop } from 'primeng/scrolltop';

@Component({
  imports: [
    RouterOutlet,
    Menubar,
    RouterLink,
    RouterLinkActive,
    ScrollTop
  ],
  selector: 'app-shell',
  templateUrl: './shell.html',
})
export class Shell {
  protected mainItems: MenuItem[] = [
    {
      label: '/photographs',
      routerLink: 'photographs',
    },
    {
      label: '/work',
      routerLink: 'work',
    },
    {
      label: '/about',
      routerLink: 'about',
    }
  ];

  protected footerItems: MenuItem[] = [
    {
      label: '/rss',
      routerLink: 'rss'
    },
    {
      label: '/changelog',
      routerLink: 'changelog'
    },
  ]

  protected menuBarPt: MenubarPassThrough = {
    root: {
      class: 'border-0 p-0 grid grid-cols-[minmax(0,1fr)_auto_minmax(0,1fr)]'
    },
    start: {
      class: 'justify-self-start'
    },
    end: {
      class: 'justify-self-end'
    },
    itemLink: {
      class: 'nav-link'
    },
  }
}
