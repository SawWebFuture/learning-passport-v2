//@types/elastic-carosuel/elastic-carsouel.d.ts

declare module 'react-elastic-carousel' {
    import * as React from 'react';
    interface CarouselsProps {
        children?: any;
        className?: string;
        style?: Object;
        verticalMode?: boolean;
        isRTL?: boolean;
        pagination?: boolean;
        transitionMS?: number;
        easing?: string;
        tiltEasing?: string;
        enableTilt?: boolean;
        itemsToShow?: number;
        itemsToScroll?: number;
        breakpoints?: any;
        initialFirstItem?: number;
        showArrows?: boolean;
        disableArrowsOnEnd?: boolean;
        focusOnSelect?: boolean;
        renderArrow?: Function;
        renderPagination?: Function;
        itemPadding?: ArrayBuffer;
        enableSwipe?: boolean;
        enableMouseSwipe?: boolean;
        preventDefaultTouchmoveEvent?: boolean;
        enableAutoPlay?: boolean;
        autoPlaySpeed?: number;
        onChange?: Function;
        onNextStart?: Function;
        onPrevStart?: Function;
        onNextEnd?: Function;
        onPrevEnd?: Function;
        onResize?: Function;
    }
    export default class Carousel extends React.Component<CarouselsProps>{
        static defaultProps: CarouselsProps;
    }
}