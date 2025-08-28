import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { RoomComponent } from './room.component';
import { FormsModule } from '@angular/forms';

const routes: Routes = [
  { path: '',  component: RoomComponent },
];

@NgModule({
  declarations: [
    RoomComponent
  ],
  imports: [
    CommonModule,
    RouterModule.forChild(routes),
    FormsModule
  ]
})
export class RoomModule { }
