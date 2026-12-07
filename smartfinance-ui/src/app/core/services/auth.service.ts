import { Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { Login } from "../../feature/auth/login/login";


@Injectable({
    providedIn:'root'
})
export class AuthService{
    private apiurl= 'https://localhost:7103/api/Users';

    constructor(private http:HttpClient){}

login(loginData:any):Observable<any>{

        return this.http.post<any>(
      `${this.apiurl}/login`,
      loginData
    );
 }

 register(registerData:any):Observable<any>{
  return this.http.post<any>(
    `${this.apiurl}`,
      registerData
  );
}
}