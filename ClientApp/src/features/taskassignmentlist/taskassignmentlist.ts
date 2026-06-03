import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { TaskAssignmentService } from '../../core/services/taskassignment-service';
import { TaskItem } from '../../core/services/model/TaskItem';
import { RouterLink } from '@angular/router';
import { ToastService } from '../../core/services/toast-service';

@Component({
  selector: 'app-taskassignmentlist',
  imports: [RouterLink, DatePipe],
  templateUrl: './taskassignmentlist.html',
  styleUrl: './taskassignmentlist.css'
})
export class TaskAssignmentList implements OnInit {
  private taskAssignmentService = inject(TaskAssignmentService);
  private toastService = inject(ToastService);

  protected isEmpty = signal(true);
  protected items = signal<TaskItem[]>([]);

  async ngOnInit() {
    try {
      this.items.set(await this.taskAssignmentService.getAll());
      if (this.items().length > 0) {
        this.isEmpty.set(false);
        this.toastService.info("Successfully retrieved task list");
      }
    } catch (error) {
      console.log(error);
      this.toastService.error("An internal error has occurred");
    }
  }

  async deleteItem(id: number) {
    try {
      const isDeleted = await this.taskAssignmentService.delete(id);
      if (isDeleted) {
        this.toastService.info("Successfully deleted item");
        this.items.set(await this.taskAssignmentService.getAll());
        this.isEmpty.set(this.items().length === 0);
      }
    } catch (error) {
      console.log(error);
      this.toastService.error("An internal error has occurred");
    }
  }
}
