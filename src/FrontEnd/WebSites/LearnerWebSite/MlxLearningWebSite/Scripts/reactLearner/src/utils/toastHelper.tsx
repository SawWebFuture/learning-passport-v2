import * as React from 'react';
import { toast, ToastOptions } from 'react-toastify';
import AppNotification from '../components/AppNotification';
import { INotificationType } from '../components/AppNotification/AppNotification';

export const toastHelper = (
    body: string,
    title: string,
    type: INotificationType,
    message: string = '',
    paramBody: string = '',
    image: string = '',
    toastOptions?: ToastOptions | undefined,
): void => {
    toast(
        <AppNotification
            body={body}
            title={title}
            type={type}
            message={message}
            image={image}
            paramBody={paramBody}
        />,
        toastOptions
    );
};