declare namespace Cypress {
  interface Chainable<Subject = any> {
    /**
     * @description Command used for authenticating into MCT instance
     * @example
     *    cy.loginByPhoneAuth()
     */
    loginByPhoneAuth(): void;

    /**
     * 
     * @param {string} token The request verification token
     * @param {string} returnUrl The request return Url
     * @description validates the account using the token and return Url returned by Identity Provider
     * @returns {Chainable<Element>} 
     */
    validateAccount(token: string, returnUrl: string): Chainable<Element>;

    /**
     * 
     * @param {string} token The request verification token
     * @param {string} returnUrl The request return Url
     * @description logs in the user using token returned from Identity Provider
     * @returns {Chainable<Element>} 
     */
    loginByToken(token: string, returnUrl: string): Chainable<Element>;

    /**
     * 
     * @description Utility command to visit root Url and click on Sign In
     * @example
     *    cy.SignIn()
     */
    signIn(): void;

    /**
     * 
     * @param {string} lessonContainerId The selector Id
     * @description Utility command for checking Lesson content
     * @example
     *    cy.checkLessonContent()
     */
    checkLessonContent(lessonContainerId: string, lesson?: import('./schema').ILesson, videoPauseDuration?: string): void;

    /**
     * 
     * @param {IQuiz} quiz 
     * @description Utility command for checking Quiz content
     * @example
     *    cy.checkPracticeQuizContent()
     */
    checkPracticeQuizContent(quiz: import('./schema').IQuiz): void;
    
    /**
     * 
     * @param {IEXam} exam 
     * @description Utility command for checking Exam content
     * @example
     *    cy.checkExamContent()
     */
    checkExamContent(exam: import('./schema').IExam): void;

    /**
   * Returns true if two DOM rectangles are overlapping
   * @param {DOMRect} rect1 the bounding client rectangle of the first element
   * @param {DOMRect} rect2 the bounding client rectangle of the second element
   * @returns {boolean} areOverlapping', (rect1:  ClientRect, rect2: ClientRect
   */
  areOverlappingCmd(rectOnRight: ClientRect, rectOnLeft: ClientRect): Chainable<Boolean>;

   /**
   * Returns true if two DOM rectangles are overlapping
   * @param {DOMRect} elementList the bounding client rectangle List of the elements
   * @returns {boolean} areOverlapping', (rect1:  ClientRect, rect2: ClientRect
   */
  areOverlappingList(elementList:  Array<ClientRect>, elementDirection: String): Chainable<Boolean>;

  /**
     * 
     * @description Utility command to visit root Url and check for complete user profile tab
     * @example
     *    cy.userProfileCheck()
     */
   userProfileCheck(): void;
  }
}
