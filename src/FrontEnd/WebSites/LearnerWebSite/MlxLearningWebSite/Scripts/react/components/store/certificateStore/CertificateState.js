import React, { createContext, useReducer } from 'react';
import CertificateReducer from './CertificateReducer';

const initialState = {
  templates: [],
  showAddCard: false,
  languagesSupported: window.LanguagesSupported
};

export const CertificateContext = createContext();

export const CertificateProvider = ({ children }) => {
  const [state, dispatch] = useReducer(CertificateReducer, initialState);

  return (
    <CertificateContext.Provider value={[state, dispatch]}>
      {children}
    </CertificateContext.Provider>
  );
};