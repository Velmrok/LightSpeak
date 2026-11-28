import { HttpClient } from '@angular/common/http';
import { inject,  Service } from '@angular/core';
import { map, Observable, tap } from 'rxjs';
import { toSection } from '../models/section';
import { HomeDto, HomeView } from '../models/home';
import { ApiResponse } from '../models/api.response';
import { SECTION_NAMES } from '../models/section.names';
import { ServersService } from './servers-service';

@Service()
export class HomeService {
  private http = inject(HttpClient);
  private serversService = inject(ServersService);

  public getHome() : Observable<HomeView> {
    return this.http.get<ApiResponse<HomeDto>>('/api/home').pipe(
      map((res): HomeView => ({
        servers: toSection(res.data.servers, res.errors, SECTION_NAMES.SERVERS),
        friends: toSection(res.data.friends, res.errors, SECTION_NAMES.PROFILE),
      })),
      tap((home) => {
        this.serversService.setSection(home.servers);
      })
    );
  }
}
