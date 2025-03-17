import React from 'react';
import { Translation } from 'react-i18next';
import { SearchSuggestionContainer, RecentSuggestion } from './styles';

const SearchSuggestions = () => {

    return (
        <Translation>
            {(translate) => (
                <SearchSuggestionContainer>
                    <RecentSuggestion>{translate('SearchInfo')}</RecentSuggestion>
                </SearchSuggestionContainer>
            )}
        </Translation>
    );
};

export default SearchSuggestions;