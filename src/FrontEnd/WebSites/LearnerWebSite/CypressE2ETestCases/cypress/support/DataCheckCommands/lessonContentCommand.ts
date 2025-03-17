import { contains } from 'cypress/types/jquery';
import {
  ILesson
} from '../../schema';

const LessonContentCheckCommand = (lessonContainerId: string, lesson?: ILesson, videoPauseDuration?: string,) => {
  cy.server();

  switch (lessonContainerId) {
    case 'content-pdf':
      // Wait for Blob Fetch
      /*
      cy.server()
      cy.route({ url: 'https://testsangamstorage.blob.core.windows.net/videos/**' }).as('getLesson');
      cy.wait('@getLesson', {timeout: 20000 });
      */
      cy.wait(10000);

      // Check if Pdf is rendered
      cy
        .get("div[id='content-pdf'] > div")
        .should('be.visible')
        .should('have.class', 'react-pdf__Document');

      // Check if Pdf Actions (Zoomin/Zoomout) are displayed
      cy
        .get('#pdf-actions', { timeout: 30000 })
        .should('be.visible')
        .children().should('have.length', 3);

      // Check if Rotate is displayed
      cy
        .wait(1000)
        .get("div[id='pdf-actions']>div", { timeout: 30000 })
        .children().eq(0).should("have.attr","aria-label","Rotate")
        .should('be.visible')
        .children().should('have.length', 1);

      // Check if the multi-page Pdfs are able to scroll correctly
      // cy
      //   .get('.ReactVirtualized__Grid')
      //   .then(($virtualScrollPane) => {
      //     cy.wrap($virtualScrollPane).scrollTo('bottom');
      //     cy.wrap($virtualScrollPane).scrollTo('top');
      //   });

      break;

    case 'content-video-link':
      // Calculate video duration in ms
      const videoDurationString: string[] = lesson.VideoDuration && lesson.VideoDuration.split(':');
      const videoDuration: number = ((+videoDurationString[0] * 60) + (+videoDurationString[1])) * 1000;
  /*
      // Wait for Media Service Video Key to be able to play videos  
      cy.server()
      cy.route({ url: 'https://testsangamams.keydelivery.westeurope.media.azure.net/**' }).as('getVideoLesson');
      cy.wait('@getVideoLesson');
  */      
      // Check if AzureMediaPlayer is rendered correctly
      cy
        .get('#azure-video-player')
        .should('be.visible');

      cy.wait(5000);

      // Click the Play button
      cy
        .get('.vjs-big-play-button ')
        .should('be.visible')
        .click();        

      // Wait for few seconds
      const timeBeforePause = videoPauseDuration ? videoPauseDuration : '0:05';
      cy.waitUntil(() => {
        return cy.get('.vjs-play-progress').then($progresBar => $progresBar.attr('data-current-time') === timeBeforePause);
      }, { timeout: videoDuration / 2 });

      // Check if Play/Pause button is visible
      cy
        .get('.vjs-play-control')
        .click({force: true})
        .invoke('attr', 'title')
        .should('be.oneOf', ["Play", "Pause"]);
        
      // Check if Play/Pause button is visible
      cy
        .get('.vjs-play-control')
        .click({force: true});

      // Check if Video Quality Menu is displayed
      cy
        .get('.amp-quality-control')
        .should('have.attr', 'aria-label', 'Video Quality Menu');

      // Check if Volume Control is displayed
      cy
        .get('.vjs-volume-control')
        .should('have.attr', 'title', 'volume level');

      // Check if Fullscreen Control is displayed
      cy
        .get('.vjs-fullscreen-control')
        .should('have.attr', 'title', 'Fullscreen');

      // Wait for video to complete
      cy.waitUntil(() => {
        return cy.get('.vjs-play-progress').then($progresBar => $progresBar.attr('data-current-time') === lesson.VideoDuration);
      }, { timeout: videoDuration / 2 });
      
      break;

    case 'content-document':

      // Wait for Office App Iframe fetch  
      cy.server()
      cy.intercept({ url: 'https://*.officeapps.live.com/**', method: 'POST' }).as('getOfficeLesson');
      cy.wait('@getOfficeLesson');

      // Check if Iframe has src Attribute
      cy
        .get('#content-document-container')
        .children().eq(0)
        .invoke('attr', 'src')
        .should('include', 'https://view.officeapps.live.com/op/embed.aspx');

      break;

    case 'content-embedded':

      // Check if the Embedded link container has src attribute
      cy
        .get('#content-embedded-link')
        .should('have.attr', 'src');

      break;
  }
};

export default LessonContentCheckCommand;