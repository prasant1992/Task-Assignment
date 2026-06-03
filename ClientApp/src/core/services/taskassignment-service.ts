import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { lastValueFrom, Observable } from 'rxjs';
import { TaskItem } from './model/TaskItem';

@Injectable({
  providedIn: 'root'
})
export class TaskAssignmentService {
  private http = inject(HttpClient);

  baseUrl = "http://localhost:5098";

  async getAll(): Promise<TaskItem[]> {
    try {
      return lastValueFrom(this.http.get<TaskItem[]>(`${this.baseUrl}/TaskItems/GetAll`));
    } catch (error) {
      console.log(error);
      throw error;
    }
  }

  async delete(id: number): Promise<boolean> {
    try {
      return lastValueFrom(this.http.get<boolean>(`${this.baseUrl}/TaskItems/Delete/${id}`));
    } catch (error) {
      throw error;
    }
  }

  create(item: TaskItem): Observable<TaskItem> {
    return this.http.post<TaskItem>(`${this.baseUrl}/TaskItems/Create`, item);
  }

  update(item: TaskItem): Observable<TaskItem> {
    return this.http.post<TaskItem>(`${this.baseUrl}/TaskItems/Update`, item);
  }
}
