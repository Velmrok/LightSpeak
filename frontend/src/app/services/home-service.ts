import { HttpClient } from '@angular/common/http';
import { inject,  Service, signal } from '@angular/core';
import { map, Observable, tap } from 'rxjs';
import { toSection } from '../models/section';
import { HomeDto, HomeView } from '../models/home';
import { ApiResponse } from '../models/api.response';
import { SECTION_NAMES } from '../models/section.names';
import { ServersService } from './servers-service';
import { DmService } from './dm.service';

@Service()
export class HomeService {
  private http = inject(HttpClient);
  private serversService = inject(ServersService);
  private dmService = inject(DmService);
  public lastUrl = signal<string | null>(null);


 
  public getHome() : Observable<HomeView> {
    return this.http.get<ApiResponse<HomeDto>>('/api/home').pipe(
      map((res): HomeView => ({
        servers: toSection(res.data.servers, res.errors, SECTION_NAMES.SERVERS),
        friends: toSection(res.data.friends, res.errors, SECTION_NAMES.PROFILE),
        dmChannels: toSection(res.data.dmChannels, res.errors, SECTION_NAMES.SERVERS),
      })),
      tap((home) => {
        this.serversService.setSection(home.servers);
        this.dmService.setSection(home.dmChannels);
        
      })
    );
  }
}

