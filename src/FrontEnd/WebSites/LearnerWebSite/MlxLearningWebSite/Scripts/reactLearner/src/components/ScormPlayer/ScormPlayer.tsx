import React, { useState, useEffect } from "react";
import DOMPurify from "dompurify";
import { Spinner, SpinnerSize } from "@fluentui/react";
import { SCO } from "../../redux/lesson/models";
import { ScormPlayerContainer, ScormPlayerFrame } from "./styles";

interface IProps {
  currentSCO: SCO | null;
}

const ScormPlayer: React.FunctionComponent<IProps> = (props: IProps) => {
  const [isLoading, setIsLoading] = useState<boolean>(true);
  
  useEffect(()=> {
    setIsLoading(true);
  },[props.currentSCO]);
  
  const onLoad = () => {
    setIsLoading(false);
  }

  return (
    <ScormPlayerContainer>
      {isLoading ? <Spinner size={SpinnerSize.large} /> : null}
      <ScormPlayerFrame
        title="scorm-player"
        src={DOMPurify.sanitize(props.currentSCO?.Url || '')}
        name="course"
        onLoad={onLoad}
      />
    </ScormPlayerContainer>
  );
}

export default ScormPlayer;