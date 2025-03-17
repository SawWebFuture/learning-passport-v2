import * as React from 'react';
import * as microsoftTeams from '@microsoft/teams-js';
import { ThemeStyle, getContext, TeamsThemeContext, PrimaryButton } from 'msteams-ui-components-react';
import { Container, HeroImage, HeroText } from './styles';

const heroImage = require('../../../Content/images/no_module.png');
const text = window.heroString;

interface Props {}
interface State {
  theme: ThemeStyle;
  fontSize: number;
}

class App extends React.Component<Props, State> {
  public state: State = {
    theme: ThemeStyle.Light,
    fontSize: 16,
  };

  constructor(props: Props) {
    super(props);
    this.onSigninClick = this.onSigninClick.bind(this);
    this.updateTheme = this.updateTheme.bind(this);
  }

  public componentDidMount(): void {
    this.setState({
      fontSize: this.pageFontSize(),
    });
    microsoftTeams.initialize();
    microsoftTeams.registerOnThemeChangeHandler(this.updateTheme);
  }

  public render(): JSX.Element {
    const context = getContext({
      baseFontSize: this.state.fontSize,
      style: this.state.theme
    });

    return (
      <TeamsThemeContext.Provider value={context}>
        <Container>
          <HeroImage src={heroImage} />
          <HeroText>{text}</HeroText>
          <PrimaryButton onClick={this.onSigninClick}>Get Started</PrimaryButton>
        </Container>
      </TeamsThemeContext.Provider>
    );
  }

  private onSigninClick(event: React.MouseEvent<HTMLButtonElement>) {
    event.preventDefault();
   
      microsoftTeams.getContext((context) => {
        let upn = context.userPrincipalName;

        microsoftTeams.authentication.authenticate({
          url: window.authUrl + "&login_hint=" + upn,
          width: 600,
          height: 535,
          successCallback: (result) => {
            window.location.assign("/");
          },
          failureCallback: (reason) => {
            window.console.log(reason);
          },
        });
      });
        
  }

  // Grabs the font size in pixels from the HTML element on your page.
  private pageFontSize = () => {
    let sizeStr = window.getComputedStyle(document.getElementsByTagName('html')[0]).getPropertyValue('font-size');
    sizeStr = sizeStr.replace('px', '');
    let fontSize = parseInt(sizeStr, 10);
    if (!fontSize) {
      fontSize = 16;
    }
    return fontSize;
  }

  private updateTheme(themeStr: string): void {
    let theme;
    switch(themeStr) {
      case 'dark':
        theme = ThemeStyle.Dark;
        break;
      case 'contrast':
        theme = ThemeStyle.HighContrast;
        break;
      case 'default':
      default:
        theme = ThemeStyle.Light;
    }
    this.setState({ theme });
  }
}

export default App;