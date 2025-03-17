import * as React from "react";

interface IProps {
  timerSeconds: number;
  handleTimeOut: () => void;
}

let timerFn: ReturnType<typeof setTimeout>;
const CountTimer: React.FC<IProps> = (props: IProps) => {
  const [timer, setTimer] = React.useState(props.timerSeconds);

  React.useEffect(() => {
    if (timer > 1) {
      timerFn = setInterval(() => setTimer(timer - 1), 1000);
    } else {
      props.handleTimeOut();
    }
    return () => {
      clearInterval(timerFn);
    };
  }, [timer]);

  return <span>{timer}</span>;
};

export default CountTimer;
