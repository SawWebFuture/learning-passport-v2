import * as React from 'react';
import ExceptionBoundary from '../components/ExceptionBoundary';
import { trackException } from './AppInsightHelper';

interface IProps {}

interface IState {
  hasError: boolean;
}

class ErrorBoundary extends React.Component<IProps, IState> {

  public state: IState = { hasError: false };

  public constructor(props: IProps) {
    super(props);
  }

  public componentDidCatch(error: Error, errorInfo: React.ErrorInfo): void {
    this.setState({
      hasError: true
    });
    trackException(error, errorInfo.componentStack as string);
  }

  public render(): JSX.Element | null {
    if (this.state.hasError) {
      return <ExceptionBoundary />;
    }
    return <React.Fragment>{this.props.children}</React.Fragment>;
  }
}

export default ErrorBoundary;