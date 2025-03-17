//@types/react-lazy-load/index.d.ts
declare module 'react-lazy-load' {
  import { Component } from "react";

  export interface LazyLoadProps {
    offset?: number | string;
    offsetVertical?: number | string;
    offsetHorizontal?: number | string;
    offsetTop?: number | string;
    offsetBottom?: number | string;
    offsetLeft?: number | string;
    offsetRight?: number | string;
    throttle?: number | string;
    debounce?: boolean;
    height?: number | string;
    width?: number | string;
	}

	export default class LazyLoad extends Component<LazyLoadProps> {
		constructor(props: LazyLoad);
	}

	export function lazyload(option: {}): LazyLoad;

	export function onContentVisible(): void;  
}