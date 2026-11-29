import { Component, OnInit } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ButtonDirective } from 'primeng/button';
import { Menubar, MenubarPassThrough } from 'primeng/menubar';
import { MenuItem } from 'primeng/api';

@Component({
  imports: [
    RouterOutlet,
    Menubar
  ],
  selector: 'app-shell',
  templateUrl: './shell.html',
})
export class Shell {
  protected items: MenuItem[] = [
    {
      label: 'Photographs',
      routerLink: 'photographs',
    },
    {
      label: 'Work',
      routerLink: 'work',
    }
  ];

  protected menuBarPt: MenubarPassThrough = {
    root: {
      class: 'border-0 p-0'
    },
    itemLabel: {
      class: 'text-xl'
    },
  }
}
