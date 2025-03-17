import { toast } from 'react-toastify';

export const toastType = {
  success: 'success',
  warn: 'warn',
  info: 'info',
  error: 'error',
}

export const toastHelper = (
  message,
  type = toastType.error,
) => {
  switch(type) {
    case toastType.success:
      return toast.success(message);
    case toastType.warn:
      return toast.warn(message);
    case toastType.info:
      return toast.info(message);
    case toastType.error:
    default:
      return toast.error(message);
  }
};
