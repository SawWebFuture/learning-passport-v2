import * as React from 'react';
import { EmptyStateContainer } from '../styles';
import { Spinner, SpinnerSize } from 'office-ui-fabric-react/lib/Spinner';

interface IState {
  Component: any;
}

const AsyncImport = (loader: () => Promise<any>) => (
  class AsyncComponent extends React.Component<any ,IState> {
    constructor(props: any) {
      super(props);
      this.state = {
        Component: null
      };
    }

    public componentWillMount(): void {
      if(!this.state.Component) {
        loader().then((Component: any) => {
          this.setState({ Component: Component.default ? Component.default : Component });
        });
      }
    }

    public render(): JSX.Element {
      return this.state.Component
        ? <this.state.Component {...this.props} />
        : <EmptyStateContainer><Spinner size={SpinnerSize.large} /></EmptyStateContainer>;
    }
  }
);

export default AsyncImport;