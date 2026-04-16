import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface ColumnInfo {
  name: string;
  detectedType: string;
  sqlServerType: string;
  sampleValue: string;
}

export interface ValidationIssue {
  column: string;
  type: string;
  severity: string;
  message: string;
  recommendation: string;
  affectedRows: number;
}

export interface IndexRecommendation {
  column: string;
  reason: string;
  script: string;
}

export interface UploadResponse {
  fileId: string;
  fileName: string;
  rowCount: number;
  message: string;
}

export interface AnalysisResult {
  fileId: string;
  fileName: string;
  totalRows: number;
  totalColumns: number;
  errorCount: number;
  warningCount: number;
  isReadyToMigrate: boolean;
  columns: ColumnInfo[];
  issues: ValidationIssue[];
  indexRecommendations: IndexRecommendation[];
}

export interface SqlScripts {
  tableName: string;
  createTableScript: string;
  insertScript: string;
  totalRows: number;
}

@Injectable({
  providedIn: 'root'
})
export class AnalysisService {
  private apiUrl = 'http://localhost:5028/api/analysis';

  constructor(private http: HttpClient) {}

  uploadFile(file: File): Observable<UploadResponse> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<UploadResponse>(`${this.apiUrl}/upload`, formData);
  }

  analyzeFile(fileId: string): Observable<AnalysisResult> {
    return this.http.get<AnalysisResult>(`${this.apiUrl}/${fileId}`);
  }

  getScripts(fileId: string, tableName: string): Observable<SqlScripts> {
    return this.http.get<SqlScripts>(
      `${this.apiUrl}/${fileId}/scripts?tableName=${tableName}`
    );
  }

}