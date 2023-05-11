import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DonationAnonymeComponent } from './donation-anonyme.component';

describe('DonationAnonymeComponent', () => {
  let component: DonationAnonymeComponent;
  let fixture: ComponentFixture<DonationAnonymeComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ DonationAnonymeComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DonationAnonymeComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
