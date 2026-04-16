import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDividerModule } from '@angular/material/divider';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import {
  AnalysisService,
  AnalysisResult,
  ColumnInfo,
  ValidationIssue,
  IndexRecommendation
} from '../../services/analysis.service';

@Component({
  selector: 'app-analysis',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTableModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatDividerModule,
    MatTooltipModule,
    MatInputModule,
    MatFormFieldModule
  ],
  templateUrl: './analysis.component.html',
  styleUrls: ['./analysis.component.scss']
})
export class AnalysisComponent implements OnInit {
  fileId: string = '';
  tableName: string = 'MigratedTable';
  isLoading = true;
  result: AnalysisResult | null = null;

  schemaColumns = ['name', 'detectedType', 'sqlServerType', 'sample'];
  issueColumns = ['severity', 'column', 'type', 'message', 'affected', 'recommendation'];
  indexColumns = ['column', 'reason', 'script'];

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private analysisService: AnalysisService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit() {
    this.fileId = this.route.snapshot.paramMap.get('fileId') || '';
    if (this.fileId) {
      this.loadAnalysis();
    }
  }

  loadAnalysis() {
    this.isLoading = true;
    this.analysisService.analyzeFile(this.fileId).subscribe({
      next: (result) => {
        this.result = result;
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.snackBar.open(
          err.error?.error || 'Failed to load analysis',
          'Close',
          { duration: 4000 }
        );
      }
    });
  }

  getSeverityClass(severity: string): string {
    switch (severity.toLowerCase()) {
      case 'error': return 'error-chip';
      case 'warning': return 'warning-chip';
      default: return 'info-chip';
    }
  }

  getTypeClass(detectedType: string): string {
    switch (detectedType) {
      case 'INTEGER':
      case 'DECIMAL': return 'type-number';
      case 'DATETIME': return 'type-date';
      case 'BOOLEAN': return 'type-boolean';
      default: return 'type-text';
    }
  }

  goToScripts() {
    this.router.navigate(['/scripts', this.fileId], {
      queryParams: { tableName: this.tableName }
    });
  }

  goBack() {
    this.router.navigate(['/upload']);
  }

  getErrorIssues(): ValidationIssue[] {
    return this.result?.issues.filter(i => i.severity === 'Error') || [];
  }

  getWarningIssues(): ValidationIssue[] {
    return this.result?.issues.filter(i => i.severity === 'Warning') || [];
  }
}