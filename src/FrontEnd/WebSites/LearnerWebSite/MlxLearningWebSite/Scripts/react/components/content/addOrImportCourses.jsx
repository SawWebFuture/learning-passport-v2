import React, { useEffect } from 'react';
import { DefaultButton } from '@fluentui/react';
import {
  AddOrImportContainer, ImportCard, ImportImage, CardsContainer,
  CardInfo, PageHeaderDiv, cardButtonStyles
} from './marketPlaceStyles';

const AddOrImportCourses = ({
  showCourse,
  category,
  BulkUploadCourses,
  showMarketPlaceDialog,
  unMountImportCourses,
  translate
}) => {
  useEffect(() => {
    return () => {
      unMountImportCourses();
    };
  }, [])
  return (
    <AddOrImportContainer>
      <PageHeaderDiv>
        <h3>{translate("ImportHeader")}</h3>
        <span>{translate("ImportHeaderInfo")}</span>
      </PageHeaderDiv>
      <CardsContainer>
        <Card
          url="/Content/images/newcourse_image.svg"
          title={translate("AddNewCourse")}
          info={translate("NewCourseInfo")}
          onClick={(e) => showCourse(e, category)}
          buttonText={translate("NewcourseSmall")}
          ariaLabel="New course"
        />
        <Card
          url="/Content/images/bulkupload_image.svg"
          title={translate("BulkUploadLabel")}
          info={translate("BulkUploadInfo")}
          onClick={() => BulkUploadCourses(category.Id)}
          buttonText={translate("Upload")}
          ariaLabel="Bulk upload"
        />
        <Card
          url="/Content/images/marketplace_image.svg"
          title={translate("Marketplace")}
          info={translate("MarketPlaceCardInfo")}
          onClick={() => showMarketPlaceDialog(category)}
          buttonText={translate("MarketPlaceImport")}
          ariaLabel="Import from market place"
        />
      </CardsContainer>
    </AddOrImportContainer>
  );
};

const Card = ({
  title, url, info, onClick, buttonText, ariaLabel,
}) => (
  <ImportCard>
    <ImportImage src={url} alt={title} />
    <CardInfo>
      <h3>{title}</h3>
      <span>
        {info}
      </span>
    </CardInfo>
    <DefaultButton ariaLabel={ariaLabel} className="card-button" styles={cardButtonStyles} onClick={onClick} text={buttonText} />
  </ImportCard>
);

export default AddOrImportCourses;