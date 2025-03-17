//@types/react-reader/index.d.ts
declare module 'react-reader' {
    import * as React from 'react';

    interface ReactReaderStyleProps {
        container: Object;
        readerArea: Object;
        containerExpaned: Object;
        titleArea: Object;
        reader: Object;
        swipeWrapper: Object;
        prev: Object;
        next: Object;
        arrow: Object;
        arrowHover: Object;
        tocBackground: Object;
        tocArea: Object;
        tocAreaButton: Object;
        tocButton: Object;
        tocButtonExpaned: Object;
        tocButtonBar: Object;
        tocButtonBarTop: Object;
        tocButtonBottom: Object;
        loadingView: Object;
    }

    interface ReactReaderProps {
        url: string | ArrayBuffer | Promise<ArrayBuffer> | null;
        location: string | number | null;
        title?: string;
        loadingView?: Element | JSX.Element;
        showToc?: boolean;
        locationChanged?: Function;
        tocChanged?: Function;
        styles?: ReactReaderStyleProps;
        swipeable?: boolean;
    }
    class ReactReader extends React.Component<ReactReaderProps>{
        static defaultProps: ReactReaderProps;
}

    interface EpubViewProps {
        url: string | ArrayBuffer;
        loadingView?: Element;
        location: string | number;
        locationChanged?: Function;
        tocChanged?: Function;
        styles?: Object;
        epubInitOptions?: Object;
        epubOptions?: Object;
        getRendition?: Function;
    }
    class EpubView extends React.Component<EpubViewProps>{}

    interface TocItemProps {
        label: string;
        href: string;
        setLocation: Function;
        styles: Object;
    }
    class TocItem extends React.Component<TocItemProps>{}
}