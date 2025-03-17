import { ReactReader, ReactReaderStyleProps } from 'react-reader';

const defaultStyle = ReactReader.defaultProps.styles;
export const styledReader: ReactReaderStyleProps = {
    container: {  ...defaultStyle!.container  },
    containerExpaned: { ...defaultStyle!.containerExpaned },
    reader: { ...defaultStyle!.reader },
    swipeWrapper: { ...defaultStyle!.swipeWrapper },
    prev: { ...defaultStyle!.prev },
    next: { ...defaultStyle!.next },
    arrowHover: { ...defaultStyle!.arrowHover },
    tocBackground: { ...defaultStyle!.tocBackground },
    tocAreaButton: { ...defaultStyle!.tocAreaButton, color: '#828282' },
    tocButton: { ...defaultStyle!.tocButton,left:0,right:10 },
    tocButtonExpaned: { ...defaultStyle!.tocButtonExpaned },
    tocButtonBar: { ...defaultStyle!.tocButtonBar },
    tocButtonBarTop: { ...defaultStyle!.tocButtonBarTop },
    tocButtonBottom: { ...defaultStyle!.tocButtonBottom },
    loadingView: { ...defaultStyle!.loadingView },
    readerArea: {
        ...defaultStyle!.readerArea,
        backgroundColor: 'white'
    },
    titleArea: {
        ...defaultStyle!.titleArea,
        color: '#828282'
    },
    arrow: {
        ...defaultStyle!.arrow,
        color: '#828282'
    },
    tocArea: {
        ...defaultStyle!.tocArea,
        background: 'white'
    }
};