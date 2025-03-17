import * as React from 'react';
import DOMPurify from 'dompurify';
import { FooterDetailsDiv, FooterText, AppText } from './styles';

interface IProps {
  footerTitle: string;
  footerText: string;
}

const DynamicFooter: React.SFC<IProps> = (props: IProps) => (
  <FooterDetailsDiv>
    <FooterText>{DOMPurify.sanitize(props.footerTitle)}</FooterText>
    <AppText>{DOMPurify.sanitize(props.footerText)}</AppText>
  </FooterDetailsDiv>
);

export default DynamicFooter;
