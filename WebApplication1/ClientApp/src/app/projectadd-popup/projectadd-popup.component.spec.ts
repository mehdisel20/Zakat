import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProjectaddPopupComponent } from './projectadd-popup.component';

describe('ProjectaddPopupComponent', () => {
  let component: ProjectaddPopupComponent;
  let fixture: ComponentFixture<ProjectaddPopupComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ProjectaddPopupComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ProjectaddPopupComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
