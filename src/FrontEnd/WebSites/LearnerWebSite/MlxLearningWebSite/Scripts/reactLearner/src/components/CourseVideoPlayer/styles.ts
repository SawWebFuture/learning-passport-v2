import styled, { StyledProps } from '../../config/styled-components';
type PlayerImageProps = StyledProps<{ image: string}>;
type PlayerLockedImageProps = StyledProps<{ image: string; isMobile: boolean }>;

export const AudioPoster = styled.div`
  display: -webkit-flex;
  display: flex;
  width: 100%;
  height: calc(100% - 45px) !important;
  flex: 1;
  padding: 0;
  position: relative;
  overflow: hidden;
  position: absolute;
  background: url(${(props: PlayerImageProps) => props.image});
  background-size: cover;
  background-position: center;
`;

export const Poster = styled.div`
  filter: blur(${(props: PlayerLockedImageProps) => props.isMobile ? '2px' : '10px'});
  -webkit-filter: blur(${(props: PlayerLockedImageProps) => props.isMobile ? '2px' : '10px'});
  display: -webkit-flex;
  display: flex;
  width: 100%;
  height: 100%;
  flex: 1;
  padding: 0;
  overflow: hidden;
  position: absolute;
  background: url(${(props: PlayerLockedImageProps) => props.image});
  background-size: cover;
  background-position: center;
  z-index: 10;
`;

export const VideoContainer = styled.div`
  height: 100%;
  width: 100%;
  background-color: black;
  margin: auto;
`;

/* Styling with UI, only when fullscreen (may not be supported in some browsers: Safari). */

export const Video = styled.video`
  height: 100%;
  width: 100%;
  .shaka-text-container {
    font-size: 15pt !important;
  }
  .shaka-text-container:fullscreen {
    font-size: 18pt !important;
  }
`;

export const textOverlayStyles = {
  position: 'absolute',
  top: '50%',
  left: '50%',
  transform: 'translate(-50%, -50%)',
  backgroundColor: 'rgba(0, 0, 0, 0.7)',
  color: 'white',
  padding: '20px',
  borderRadius: '10px',
  fontSize: '16px',
  textAlign: 'center',
  zIndex: 1000,
};
