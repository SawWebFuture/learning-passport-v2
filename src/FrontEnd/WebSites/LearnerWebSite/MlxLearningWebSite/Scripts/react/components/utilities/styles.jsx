const background = '#52197C';

export const styles = {
    background: background
}

export const imagefilePath = {
    "width": "61px",
    "height": "37px",
    "marginBottom": "7px"
}

export const showLessMoreButtonStyles = {
    root: {
        selectors: {
            '@media screen and (max-width: 1097px)': {
                display: 'none'
            },
        }
    }
};

export const showMoreMoreButton = {
    root: {
        display: 'none',
        selectors: {
            '@media screen and (max-width: 1097px)': {
                display: 'inline-block'
            },
        }
    }
};

export const publishButtonStyle = {
    root: {
        selectors: {
            '@media screen and (max-width: 480px)': {
                minWidth: '32px',
                width: '32px'
            }
        }
    },
    label: {
        selectors: {
            '@media screen and (max-width: 480px)': {
                display: 'none'
            }
        }
    }
};

export const addIconButtonStyle = {
    root: {
        selectors: {
            '@media screen and (max-width: 1097px)': {
                display: 'none'
            }
        }
    },
    icon: {
        color: 'rgb(51, 51, 51)'
    }
};

export const groupNameTextFieldStyles = {
    root: {
        paddingBottom: 12
    }
};

export const navbarActionButtonStyles = {
    root: {
        height: 42,
        backgroundColor: '#4B2177',
        borderColor: '#4B2177',
        color: '#FFF',
        flex: 1,
        '&.category-marketplace-button': {
            marginLeft: 2,
        },
        selectors: {
          ":hover": {
            "&.ms-Button": {
              backgroundColor: '#4B2177',
              color: '#FFF',
            }
          },
          ":active": {
            "&.ms-Button": {
              backgroundColor: '#4B2177 !important',
              color: '#FFF !important',
            }
          }
        }
    },
    textContainer: {
        flex: 'none'
    }
}

export const CroppingSlider = {
    root: {
      width: "100%",
    },
    container:{
      width:'100%',
    },
    slideBox: {
      width: '100%',
    },
    lineContainer: {
      width:'100%'
    },
    line: {
      width: '100%',
    },
    thumb: {
      height: 15,
      width: 15,
      border: "2px solid rgb(128,0,128)",
    },
    activeSection: {
        backgroundColor:"rgb(128,0,128)"
    },
    inactiveSection: {
        backgroundColor:"rgba(128,0,128,0.3)"
    },
};

export const CroppingDialog = {
    header: {
        height: '0'
    }
}

export const CroppingDialogTitle = {
    height: '0',
    padding: '0'
}

export const HorizontalStackStyles = {
    root: {
        width: '100%'
    }
};

export const HorizontalReducedStackStyles = {
    root: {
        width: '80%'
    }
};

export const HorizontalStackContainerStyles = {
    root: {
        width: '100%',
        marginTop: '20px',
        marginBottom: '30px'
    }
};

export const StackItemStyles = {
    root: {
        alignItems: 'center',
        display: 'flex',
        justifyContent: 'center',
        width: '100%'
    },
};

export const StackItemCentered = {
    root: {
        alignItems: 'center',
        display: 'flex',
        justifyContent: 'center'
    },
};

export const ButtonAsLinkStyles = {
    root: {
        border: 'none',
        height: 'auto',
        color: 'rgb(0, 120, 212)',
        padding: '0px',
        fontSize: '13px',
    }
};

export const viewAsLearnerButtontStyles = {
    root: {
      height: 42,
      backgroundColor: '#4B2379',
      borderColor: '#4B2379',
      color: '#FFF',
      flex: 1,
      borderRadius: 4,
      margin: '10px 0px',
      padding: '8px 16px',
      selectors: {
        ":hover": {
          "&.ms-Button": {
            backgroundColor: '#4B2379',
            color: '#FFF',
          }
        },
        ":active": {
          "&.ms-Button": {
            backgroundColor: '#4B2379 !important',
            color: '#FFF !important',
          }
        }
      }
    }
  }
