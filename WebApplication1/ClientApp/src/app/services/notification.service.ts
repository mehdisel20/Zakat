/*import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable , Subject } from 'rxjs';
import { environment } from 'src/environments/environment.prod';
import * as signalR from "@microsoft/signalr";


@Injectable({
  providedIn: 'root'
})
export class NotificationService {
 
  private hubConnection!: signalR.HubConnection;
  private notificationsSubject: Subject<any[]> = new Subject<any[]>();
  private notifications: any[] = []; 

  

  readonly baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {
    this.startConnection();
   }

    startConnection(): void {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(this.baseUrl+'notificationHub')
      .build();

    this.hubConnection.start()
      .then(() => {
        console.log('Connection started');
        //this.registerNotificationsListener();
      })
      .catch(err => console.log('Error while starting connection: ' + err));

      this.hubConnection.on("ReceiveNotification", (data) => {
        this.notifications.push(data);
        console.log(this.notifications);
      });
  }

   /*registerNotificationsListener(): void {
    
    this.hubConnection.on('ReceiveNotification', (notification) => {
      // Ajouter la nouvelle notification à la liste existante

      console.log('afteeer ',this.notifications);
      console.log('subjet', this.notificationsSubject);
      this.notifications.push(notification);
      // Mettre à jour le sujet avec la nouvelle liste de notifications
      this.notificationsSubject.next(this.notifications);
    });
  }

  getAllNotifications(): Observable<any[]> {
    return this.http.get<any[]>(this.baseUrl +'Notifications/get-notification');
  }

  public getNotifications(): Observable<any[]> {
    return this.notificationsSubject;
  }

 

}*/

import { Injectable } from '@angular/core';
import * as signalR from "@microsoft/signalr";
import { BehaviorSubject, Observable, Subject } from 'rxjs';
import { environment } from 'src/environments/environment.prod';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class NotificationService {
  private hubConnection!: signalR.HubConnection;
  //private notifications = new Subject<string>();

  private notificationsSubject: BehaviorSubject<any[]> = new BehaviorSubject<any[]>([]);
  private notifications: any[] = [];
  readonly baseUrl = environment.apiUrl;
 

  constructor(private http:HttpClient) { 
    this.initializeSignalR();
    this.loadInitialNotifications();
  }

  private initializeSignalR() {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl( this.baseUrl+"notificationHub") 
      .build();

    this.hubConnection.start().then(() => {
      console.log('SignalR Connected');
    }).catch(err => console.error('Error while starting SignalR connection: ' + err));

    /*this.hubConnection.on("ReceiveNotification", (message: string) => {
      this.notifications.next(message); // Émettre la notification reçue
    });

    this.hubConnection.on("ReceiveNotificationDonation", (message: string) => {
      this.notifications.next(message); // Émettre la notification reçue
    });*/

    this.hubConnection.on("ReceiveNotification", (notification) => {
      this.notifications.push(notification);
      this.notificationsSubject.next(this.notifications);
    });
  }

 /* getNotifications() {
    return this.notifications.asObservable();
  }*/

  private loadInitialNotifications() {
    this.http.get<any[]>(this.baseUrl + 'Notifications/get-notification')
      .subscribe(data => {
        console.log(data);
        this.notifications = data;
        this.notificationsSubject.next(this.notifications);
      });
  }
  getNotifications(): Observable<any[]> {
    console.log("get notif", this.notificationsSubject.asObservable());
    return this.notificationsSubject.asObservable();
  }

  markAsRead(notificationId: number): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}Notifications/mark-as-read/${notificationId}`, {});
  }
}
