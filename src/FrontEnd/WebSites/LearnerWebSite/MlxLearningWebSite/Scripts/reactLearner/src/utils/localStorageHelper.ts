export enum LocalStorageKeys {
    ShowAppNavbarSearchKey = 'showAppNavbarSearch',
    HideAppNavbarForLearner = 'hideAppNavbarForLearner',
    ShowDeleteNotification = 'showDeleteNotification',
};

export const GetLocalStorageItem = (key: LocalStorageKeys) => {
    const value = localStorage.getItem(key);
    if (value === null) {
        return undefined;
    }
    return value;
};

export const SetLocalStorageItem = (key: LocalStorageKeys, value: string) => {
    localStorage.setItem(key, value);
};