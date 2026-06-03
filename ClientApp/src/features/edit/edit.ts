import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { TaskAssignmentService } from '../../core/services/taskassignment-service';
import { TaskItem } from '../../core/services/model/TaskItem';
import { ToastService } from '../../core/services/toast-service';

@Component({
  selector: 'app-edit',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './edit.html',
  styleUrl: './edit.css'
})
export class Edit implements OnInit {
  protected editForm: FormGroup = new FormGroup({});
  private taskAssignmentService = inject(TaskAssignmentService);
  private toastService = inject(ToastService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  private currentItem: TaskItem | undefined;

  ngOnInit(): void {
    this.initialiseForm();
    this.loadItem();
  }

  private initialiseForm(): void {
    this.editForm = new FormGroup({
      title: new FormControl('', Validators.required),
      description: new FormControl(''),
      isCompleted: new FormControl(false)
    });
  }

  private async loadItem(): Promise<void> {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    try {
      const items = await this.taskAssignmentService.getAll();
      this.currentItem = items.find(i => i.id === id);
      if (!this.currentItem) {
        this.toastService.error('Task item not found');
        this.router.navigateByUrl('/');
        return;
      }
      this.editForm.patchValue({
        title: this.currentItem.title,
        description: this.currentItem.description,
        isCompleted: this.currentItem.isCompleted
      });
    } catch (error) {
      console.log(error);
      this.toastService.error('An internal error has occurred');
    }
  }

  onSubmit(): void {
    if (!this.currentItem) return;
    const updated: TaskItem = {
      ...this.currentItem,
      title: this.editForm.value.title,
      description: this.editForm.value.description,
      isCompleted: this.editForm.value.isCompleted,
      updatedAt: new Date().toISOString()
    };
    this.taskAssignmentService.update(updated).subscribe({
      next: () => {
        this.toastService.info('Task updated successfully');
        this.router.navigateByUrl('/');
      },
      error: () => this.toastService.error('Unable to update task')
    });
  }
}
