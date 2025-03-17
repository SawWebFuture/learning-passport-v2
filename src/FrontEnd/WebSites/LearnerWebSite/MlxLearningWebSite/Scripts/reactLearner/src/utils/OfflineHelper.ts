import { IProfileData } from '../redux/profile/models';
import { AppConfig } from '../config/appConfig';

export const processPutProfileData = (profileResponse: IProfileData): IProfileData => {
    if(AppConfig.isHubDevice && profileResponse['Phone Number']) {
        profileResponse['Phone Number'] = GetUserInfo().EmailAddress;
    }
    return profileResponse;
};
