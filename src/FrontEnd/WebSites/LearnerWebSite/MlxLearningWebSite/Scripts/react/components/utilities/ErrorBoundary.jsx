import * as React from 'react';
import { Translate } from 'react-localize-redux';
import { PrimaryButton } from 'office-ui-fabric-react/lib/Button';
import { trackException } from './AppInsighthelper.jsx';

class ErrorBoundary extends React.Component {
  state = { hasError: false };

  componentDidCatch(error, errorInfo) {
    this.setState({
      hasError: true
    });
    trackException(error, errorInfo.componentStack);
  }

  render() {
    if (this.state.hasError) {
      return (
        <Translate>
          {({ translate }) => (
            <div className="error-boundary-div">
              <img className="error-boundary-img" src="/Content/images/errorBoundary.png" alt={translate('BrokenImage')} />
              <h1 className="error-boundary-heading">{translate('ErrorBoundaryHeading')}</h1>
              <p className="error-boundary-sub-heading">{translate('ErrorBoundarySubHeading')}</p>
              <PrimaryButton name="Refresh" onClick={() => location.reload()} text={translate('Refresh')} />
            </div>
          )}
        </Translate>
      );
    }

    return this.props.children;
  }
}

export default ErrorBoundary;