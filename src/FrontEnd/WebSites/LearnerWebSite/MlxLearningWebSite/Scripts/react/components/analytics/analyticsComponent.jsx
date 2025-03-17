import React from 'react';
import { Route } from "react-router-dom";
import Overview from './overviewComponent.jsx';
import Category from './categoryComponent.jsx';
import Course from './courseComponent.jsx';
import ErrorBoundary from '../utilities/ErrorBoundary.jsx';

const {
  SuperAdministrator,
  Administrator
} = window;

class Analytics extends React.Component {
  render() {
    return (
      <div>
        {(SuperAdministrator == 'True') &&
          <ErrorBoundary>
            <Route exact path='/analytics' component={Overview} />
          </ErrorBoundary>
        }
        {(SuperAdministrator == 'True' || Administrator == 'True') &&
          <ErrorBoundary>
            <Route path='/analytics/catergory' component={Category} />
          </ErrorBoundary>
        }
        <ErrorBoundary>
          <Route path='/analytics/course' component={Course} />
        </ErrorBoundary>
      </div>
    )
  }
}

export default Analytics;
