import React from 'react';
import { IconButton } from 'office-ui-fabric-react/lib/Button';
import { Dialog, DialogType } from 'office-ui-fabric-react/lib/Dialog';
import { Modal } from 'office-ui-fabric-react/lib/Modal';
import Alert from 'react-s-alert';
import DOMPurify from 'dompurify';
import { trackException } from './AppInsighthelper.jsx';
import ScrollableDetailsGrid from '../analytics/ScrollableDetailsGrid.jsx';
import { formatLanguageCode } from './courseHelper';
import { MsLearnContentId } from '../utilities/constants';

//overview ajax call
export function getanalyticsAjax(callback, translate) {
    $.ajax({
        url: '/api/v2/admin/analytics',
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data) {
            if (data && data.error == null) {
                if(callback){
                    callback(data);
                }
            } else{
                Alert.error(translate('ErrorLoad_analytics'));
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'getanalyticsAjax');
            Alert.error(translate('ErrorLoad_analytics'));
        }
    });
}
//categories ajax
export function getCategoriesAjax(callback, props, translate) {
    $.ajax({
        url: '/api/v2/admin/analytics?categoryId='+ props.offerId,
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data) {
            if(props.offerId !== undefined && props.OfferName !== undefined){
                if (data && data.error == null) {
                    if(callback){
                        callback(data, props);
                    }
                } 
            }else {
                Alert.error(translate('ErrorLoad_CategoriesAndModules'));
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'getCategoriesAjax');
            Alert.error(translate('ErrorLoad_CategoriesAndModules'));
        }
    });
}

//[TODO] Most of the methods are using same code, can write common method which can hanle all kind of request, method can take URL, data and method etc.
export function getCourseLearnerAnalyticsWithSearchAjax(callback, props, searchTerm, translate) {

    $.ajax({
        url: '/api/v1/admin/course/' + props.courseId + '/learnerAnalytics?searchTerm=' + searchTerm,
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data) {
            if(props.courseId !== undefined){
                if (data && data.error == null) {
                    if(callback){
                        callback(data, searchTerm == '');
                    }
                } 
            } else {
                Alert.error(translate('ErrorLoad_learner'));
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'getCourseLearnerAnalyticsAjax');
            Alert.error(translate('ErrorLoad_learner'));
        }
    });
}

export function getCourseLessonAnalyticsAjax(callback, props, translate) {
    
    $.ajax({
        url: '/api/v1/admin/course/' + props.courseId + '/lessonAnalytics',
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data) {
            if(props.courseId !== undefined){
                if (data && data.error == null) {
                    if(callback){
                        callback(data);
                    }
                } 
            } else {
                Alert.error(translate('ErrorLoad_learner'));
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'getCourseLessonAnalyticsAjax');
            Alert.error(translate('ErrorLoad_learner'));
        }
    });
}

export function getCourseQuizAnalyticsAjax(callback, props, translate) {
    
    $.ajax({
        url: '/api/v1/admin/course/' + props.courseId + '/quizAnalytics',
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data) {
            if(props.courseId !== undefined){
                if (data && data.error == null) {
                    if(callback){
                        callback(data);
                    }
                } 
            } else {
                Alert.error(translate('ErrorLoad_learner'));
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'getCourseLearnerAnalyticsAjax');
            Alert.error(translate('ErrorLoad_learner'));
        }
    });
}

export function getCourseGraphAnalyticsAjax(callback, props, translate) {
    
    $.ajax({
        url: '/api/v1/admin/category/' + props.offerId + '/course/' + props.courseId + '/graphAnalytics',
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data) {
            if(props.offerId !== undefined && props.courseId !== undefined){
                if (data && data.error == null) {
                    if(callback){
                        callback(data);
                    }
                } 
            } else {
                Alert.error(translate('ErrorLoad_learner'));
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'getCourseLearnerAnalyticsAjax');
            Alert.error(translate('ErrorLoad_learner'));
        }
    });
}

//learner report card ajax
export function getLearnerQuizReport(callback, courseId, UserID, Contact, translate){
    $.ajax({
        url: '/api/v1/Analytics/Course/' + courseId +'/Learner/' + UserID,
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data) {
            if(callback){
                callback(data, Contact)
            }
        }, error: function (errorThrown) {
            trackException(errorThrown, 'getLearnerQuizReport');
            Alert.error(translate('kcjs_ReportError'));
        }
    });
}
//learner report quiz score ajax
export function getquizModalRecord(callback, courseId, ModuleId, UserID, translate){
    $.ajax({
        url: '/api/v1/Analytics/Course/' + courseId + '/Quiz/' + ModuleId +'/Learner/' + UserID,
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if(data != null && data != 'undefined'){
                if(callback){
                    callback(data)
                }
            }
            else
            {
                Alert.error(translate('kcjs_ReportError'));               
            }
        },
        error: function (error) {
            trackException(error, 'getquizModalRecord');
            Alert.error(translate('kcjs_ReportError'));            
        }
    });
}
// line charts data sourse
export const getLearnersEnrolledSeries = (translate) => ({
    series: [{
        field: "NoOfLearnersEnrolled",
        name: translate('TotalUsersOnThePlatform'),
        categoryField: "EnrollmentDate",
        color: '#634D8A'
    }],
    valueAxis: {
        labels: {
            format: "{0}",
            color: "#575757",
            font: "12px Segoe UI,Arial,Helvetica,sans-serif"
        },
        title: {
            text: translate('NoOfUsers'),
            color: "#575757",
            font: "12px Segoe UI,Arial,Helvetica,sans-serif"
        },
        line: {
            visible: false
        },
        axisCrossingValue: -10
    },
});
export const getCourseEnrollmentsSeries = (translate) => ({
    series: [{
        field: "NoOfCourseEnrollments",
        name: translate('CourseEnrolmentsAcrossCategories', { 0: translate(window.CourseMap), 1: translate(window.CollegesMap) }),
        categoryField: "DateValue",
        color: '#575757'
    },{
        field: "NoOfLearnersCompleted",
        name: translate('CompletionsAcrossCategories', { 0: translate(window.CollegesMap) }),
        categoryField: "DateValue",
        color: '#634D8A'
    }],
    valueAxis: {
        labels: {
            format: "{0}",
            color: "#575757",
            font: "12px Segoe UI,Arial,Helvetica,sans-serif"
        },
        title: {
            text: translate('NoOfCourseEnrolmentsAndCompletions', { 0: translate(window.CourseMap) }),
            color: "#575757",
            font: "12px Segoe UI,Arial,Helvetica,sans-serif"
        },
        line: {
            visible: false
        },
        axisCrossingValue: -10
    }
});

export function learnerChart(Name, translate){
    let LearnersEnrolledSeries = {
        series: [{
            field: "NoOfLearnersEnrolled",
            name: `${translate('EnrolmentsIn')} ${Name}`,
            categoryField: "EnrollmentDate",
            color: '#634D8A'
        }],
        valueAxis: {
            labels: {
                format: "{0}",
                color: "#575757",
                font: "12px Segoe UI,Arial,Helvetica,sans-serif"
            },
            title: {
                text: translate('TotalLearners'),
                color: "#575757",
                font: "12px Segoe UI,Arial,Helvetica,sans-serif"
            },
            line: {
                visible: false
            },
            axisCrossingValue: -10
        },
    }
    return LearnersEnrolledSeries;
} 
export function courseChart(Name, translate){
    let CourseEnrollmentsSeries = {
        series: [{
            field: "NoOfCourseEnrollments",
            name: `${translate('CourseEnrolmentsIn', { 0: translate(window.CourseMap) })} ${Name}`,
            categoryField: "DateValue",
            color: '#575757'
        },{
            field: "NoOfLearnersCompleted",
            name: `${translate('CompletionsIn')} ${Name}`,
            categoryField: "DateValue",
            color: '#634D8A'
        }],
        valueAxis: {
            labels: {
                format: "{0}",
                color: "#575757",
                font: "12px Segoe UI,Arial,Helvetica,sans-serif"
            },
            title: {
                text: translate('NoOfCourseEnrolmentsAndCompletions', { 0: translate(window.CourseMap) }),
                color: "#575757",
                font: "12px Segoe UI,Arial,Helvetica,sans-serif"
            },
            line: {
                visible: false
            },
            axisCrossingValue: -10
        }
    }
    return CourseEnrollmentsSeries;
}
export const ListBox = (props) =>{
    return(<div className="ms-Grid-col ms-sm6 ms-md6 ms-lg6">
        <div className="progress-thumbnail">
            {props.datasource.length > 5 && <IconButton
                iconProps={{ iconName: 'Split' }}
                title={props.translate('Expand')}
                ariaLabel='Expand'
                className="expandPopup"
                onClick={() => props.opendialog(props.datasource, props.heading +" "+ props.caption)}
            />}
            <h5 className="text-uppercase">{props.heading} <span>{props.caption} ({props.datasource.length})</span></h5>
            {props.children}
        </div>
    </div>)
}
export const ProgressBox = (props) => {
    return(<div className="ms-Grid-col ms-sm6 ms-md6 ms-lg6">
        <div className="progress-thumbnail">
            <h5 className="text-uppercase"><span>{props.heading}</span> {props.caption}</h5>
            {props.children}
        </div>
    </div>)
}

export const DialogBox = (props) => {
    return(<Dialog
        hidden={props.hideDialog}
        onDismiss={props.closeDialog}
        dialogContentProps={{
            type: DialogType.largeHeader,
            title: props.title+" ("+ props.datasource.length +")",
        }}
        modalProps={{
            isBlocking: false,
            containerClassName: 'ms-dialogMainOverride ms-modal-dialog'
        }}
        >
            <IconButton 
                iconProps={{ iconName: 'Cancel' }} 
                title={props.translate('CancelSmall')}
                ariaLabel="Cancel"
                className="ms-dialog-cancel"
                onClick={props.closeDialog}/>
        <ul className="listCourseItems">
            {props.datasource.map((itm, idx)=>{
                return(<li key={idx} tabindex={idx}>{itm.CourseName || itm.ModuleName }</li>)
            })}
        </ul>
    </Dialog>)
}

export const ModalLearner = (props) => {
    const { translate } = props;
    return(<Modal
        isOpen={props.openModal}
        onDismiss={props.dismissModal}
        isBlocking={false}
        containerClassName="ms-modalExample-container"
    >
        <div className="ms-modalExample-header">
            {props.quizFlag && <IconButton 
                iconProps={{ iconName: 'ChromeBack' }} 
                title={translate('Backsmall')}
                ariaLabel="back" 
                className="ms-dialog-back"
                onClick={props.backDialog}/>}

            <span className="ms-modalheading">{props.title}</span>
            {!props.quizFlag && <IconButton 
                iconProps={{ iconName: 'Cancel' }} 
                title={translate('CancelSmall')}
                ariaLabel="Cancel" 
                className="ms-dialog-cancel"
                onClick={props.closeDialog}/>}
        </div>
        <div className="ms-modalExample-body" data-is-scrollable="true" style={props.modalHeaderHeight > 0 ? {height: "calc(80vh - "+props.modalHeaderHeight+"px)", marginTop: props.modalHeaderHeight+"px"} : {}}>
            {!props.quizFlag &&<div>
                {props.learnerQuizCount > 0 &&
                <ScrollableDetailsGrid
                    items={props.learnerQuizDatasourse}
                    title={translate('Quizzes')}
                    count={props.learnerQuizCount}
                    columns={learnerQuizColumns(translate)}
                    onActiveItemChanged={props.onActiveLearnerQuizRowCallback}
                    ariaLabelForGrid="Learner Quizzes Grid"
                    rowsClickable={true}
                />}
                {props.learnerLessonCount > 0 &&
                <ScrollableDetailsGrid
                    items={props.learnerLessonDatasourse}
                    title={translate('Lessons')}
                    count={props.learnerLessonCount}
                    columns={learnerLessonColumns(translate)}
                    rowsClickable={false}
                    ariaLabelForGrid="Learner Lessons Grid"
                />}
            </div>}

            {props.quizFlag &&
            <ScrollableDetailsGrid
                    items={props.quizModalDatasourse}
                    title={translate('Score')}
                    count={props.quizModalCount}
                    columns={quizModalColumns(translate)}
                    ariaLabelForGrid="Scores Grid"
                    rowsClickable={false}
                />}
            
        </div>
    </Modal>)
}

export const sortGridItems = (items, columnKey, isSortedDescending) => {
    const key = columnKey;
    switch(key) {
        case 'CourseCompletion' : 
            return items.slice(0).sort((a, b) => ((isSortedDescending ? parseInt(a[key].split(' ')[0]) < parseInt(b[key].split(' ')[0]) : parseInt(a[key].split(' ')[0]) > parseInt(b[key].split(' ')[0])) ? 1 : -1));
        default:
            return items.slice(0).sort((a, b) => ((isSortedDescending ? a[key] < b[key] : a[key] > b[key]) ? 1 : -1));
    }
}

export const getNewSortedGridData = (columns, column, items) => {
    const newColumns = columns.slice();
    const currColumn = newColumns.filter(currCol => column.key === currCol.key)[0];
    newColumns.forEach((newCol) => {
        if (newCol === currColumn) {
            currColumn.isSortedDescending = !currColumn.isSortedDescending;
            currColumn.isSorted = true;
        }
        else {
            newCol.isSorted = false;
            newCol.isSortedDescending = true;
        }
    });
    const newItems = sortGridItems(items, currColumn.fieldName, currColumn.isSortedDescending);
    return { newColumns, newItems };
}

const getClassNameForText = (text) => {
    switch(text){
        case "NOT ATTEMPTED":
        case "NOT APPLICABLE":
            return "text-danger";
        case "Easy":
            return "text-easy";
        case "Hard":
            return "text-hard";
        default:
            return "";
    }
}

/** Returns column width based on given percentage to the screen resolution */
export const getListCoumnWidth = (percentage) => {
    const analyticsContainerWidth = window.innerWidth - 120; // 120 => removing side nav bar width from screen inner width
    return ((analyticsContainerWidth * percentage) / 100);
}

export const getCategoryColumns = (translate) => ([
    {
        key: 'OfferName',
        name: translate('CategoryName', { 0: translate(window.CollegeMap) }),
        fieldName: 'OfferName',
        minWidth: 240,
        maxWidth: getListCoumnWidth(25),
        isResizable: true,
        data: 'string',
        ariaLabel: 'Category Name',
    },
    {
        key: 'TotalModules',
        name: translate('NumberOfCourses'),
        fieldName: 'TotalModules',
        minWidth: 150,
        maxWidth: getListCoumnWidth(23),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Total number of Courses in this Category'
    },
    {
        key: 'CourseEnrollments',
        name: translate('CourseEnrolment', { 0: translate(window.CourseMap) }),
        fieldName: 'CourseEnrollments',
        minWidth: 150,
        maxWidth: getListCoumnWidth(23),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Total number of unique learners registered in this category'
    },
    {
        key: 'CourseCompletion',
        name: translate('CourseCompletion', { 0: translate(window.CourseMap) }),
        fieldName: 'CourseCompletion',
        minWidth: 150,
        maxWidth: getListCoumnWidth(23),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Total number of completions of Courses in this category'
    }
]);

export const getCourseColumns = (translate) => ([
    {
        key: 'ModuleName',
        name: translate('CourseNameStatic'),
        fieldName: 'ModuleName',
        minWidth: 180,
        maxWidth: getListCoumnWidth(20),
        isResizable: true,
        data: 'string',
        ariaLabel: 'Course Name',
    },
    {
        key: 'Lessons',
        name: translate('TotalLessons'),
        fieldName: 'Lessons',
        minWidth: 100,
        maxWidth: getListCoumnWidth(18),
        isResizable: true,
        data: 'number',
        onRender: (item) => item.ImportContentType != MsLearnContentId ? item.Lessons : "NA",
        ariaLabel: 'Total number of lessons in this Course'
    },
    {
        key: 'Quizzes',
        name: translate('TotalQuizzes'),
        fieldName: 'Quizzes',
        minWidth: 100,
        maxWidth: getListCoumnWidth(18),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Total number of assessments in this Course',
        onRender: (item) => { return item.ImportContentType != MsLearnContentId ? <div className={getClassNameForText(item.Quizzes)}>{item.Quizzes}</div> : "NA" }
    },
    {
        key: 'LearnersEnrolled',
        name: translate('CourseEnrolment', { 0: translate(window.CourseMap) }),
        fieldName: 'LearnersEnrolled',
        minWidth: 150,
        maxWidth: getListCoumnWidth(20),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Total number of learners who registered for this Course',
        onRender: (item) => { return <div className={getClassNameForText(item.LearnersEnrolled)}>{item.LearnersEnrolled}</div> }
    },
    {
        key: 'CourseCompletion',
        name: translate('CourseCompletion', { 0: translate(window.CourseMap) }),
        fieldName: 'CourseCompletion',
        minWidth: 150,
        maxWidth: getListCoumnWidth(20),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Total number of learners who have completed this course'
    }
]);

export const getLessonColumns = (translate) => ([
    {
        key: 'LessonName',
        name: translate('LessonName'),
        fieldName: 'LessonName',
        minWidth: 350,
        maxWidth: getListCoumnWidth(45),
        isResizable: true,
        data: 'string',
        ariaLabel: 'Lesson Name',
    },
    {
        key: 'NumberOfLearnersWhoCompletedLesson',
        name: translate('NumberOfLearnersWhoCompletedLesson'),
        fieldName: 'NumberOfLearnersWhoCompletedLesson',
        minWidth: 350,
        maxWidth: getListCoumnWidth(50),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Total number of times this lesson has been completed'
    }
]);

export const getLearnerColumns = (translate) => ([
    {
        key: 'LearnerName',
        name: translate('LearnerName'),
        fieldName: 'LearnerName',
        minWidth: 90,
        maxWidth: getListCoumnWidth(15),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Learner Name'
    },
    {
        key: 'Contact',
        name: translate('Contact'),
        fieldName: 'Contact',
        minWidth: 90,
        maxWidth: getListCoumnWidth(15),
        isResizable: true,
        data: 'string',
        ariaLabel: 'Contact'
    },
    {
        key: 'CourseCompletionPercentage',
        name: translate('CourseCompletionPercentage', { 0: translate(window.CourseMap) }),
        fieldName: 'CourseCompletionPercentage',
        minWidth: 150,
        maxWidth: getListCoumnWidth(16),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Progress of the learner in this course calculated as number of lessons / assessments completed total number of lessons assessments',
        onRender: (item) => { return <div className={getClassNameForText(item.CourseCompletionPercentage)}>{item.CourseCompletionPercentage}</div> }
    },
    {
        key: 'ContentLanguage',
        name: translate('CourseLanguage'),
        fieldName: 'ContentLanguage',
        minWidth: 90,
        maxWidth: getListCoumnWidth(15),
        isResizable: true,
        data: 'string',
        ariaLabel: 'Course Language',
        onRender: (item) => <div className={getClassNameForText(item.ContentLanguage)}>{DOMPurify.sanitize(window.LanguagesSupported[formatLanguageCode(item.ContentLanguage)])}</div>,
    },
    {
        key: 'LessonsCompleted',
        name: translate('LessonsCompleted'),
        fieldName: 'LessonsCompleted',
        minWidth: 120,
        maxWidth: getListCoumnWidth(16),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Total number of lessons completed by this learner'
    },
    {
        key: 'QuizzesCompleted',
        name: translate('QuizzesCompleted'),
        fieldName: 'QuizzesCompleted',
        minWidth: 120,
        maxWidth: getListCoumnWidth(16),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Total number of assessments completed by this learner'
    },
    {
        key: 'AverageScore',
        name: translate('AverageScore'),
        fieldName: 'AverageScore',
        minWidth: 100,
        maxWidth: getListCoumnWidth(16),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Average score across all assessments completed by this learner calculated as sum of scores from all the completed assessments / number of assessments',
        onRender: (item) => { return <div className={getClassNameForText(item.AverageScore)}>{item.AverageScore}</div> }
    }
]);

export const getQuizColumns = (translate) => ([
    {
        key: 'QuizName',
        name: translate('QuizName'),
        fieldName: 'QuizName',
        minWidth: 120,
        maxWidth: getListCoumnWidth(25),
        isResizable: true,
        data: 'string',
        ariaLabel: 'Quiz Name'
    },
    {
        key: 'TotalQuestions',
        name: translate('TotalQuestions'),
        fieldName: 'TotalQuestions',
        minWidth: 150,
        maxWidth: getListCoumnWidth(25),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Total number of questions in this assessment'
    },
    {
        key: 'Attempts',
        name: translate('Attempts'),
        fieldName: 'Attempts',
        minWidth: 150,
        maxWidth: getListCoumnWidth(23),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Total number of attempts in this assessment'
    },
    {
        key: 'AverageScore',
        name: translate('AverageScore'),
        fieldName: 'AverageScore',
        minWidth: 150,
        maxWidth: getListCoumnWidth(25),
        isResizable: true,
        data: 'number',
        ariaLabel: 'Average score of all learners who have completed this assessment',
        onRender: (item) => { return <div className={getClassNameForText(item.AverageScore)}>{item.AverageScore}</div> }
    }
]);

export const learnerLessonColumns = (translate) => ([
    {
        key: 'Title',
        name: translate('LessonName'),
        fieldName: 'Title',
        minWidth: 350,
        maxWidth: 400,
        isResizable: true,
        data: 'string',
        ariaLabel: 'Lesson Name',
    },
    {
        key: 'IsCompleted',
        name: translate('IsLessonCompleted'),
        fieldName: 'IsCompleted',
        minWidth: 350,
        maxWidth: 400,
        isResizable: true,
        data: 'number',
        ariaLabel: 'Is Completed'
    }
]);

export const learnerQuizColumns = (translate) => ([
    {
        key: 'Title',
        name: translate('QuizName'),
        fieldName: 'Title',
        minWidth: 350,
        maxWidth: 400,
        isResizable: true,
        data: 'string',
        ariaLabel: 'Quiz Name'
    },
    {
        key: 'Score',
        name: translate('QuizScore'),
        fieldName: 'Score',
        minWidth: 350,
        maxWidth: 400,
        isResizable: true,
        data: 'boolean',
        ariaLabel: 'Assessment Score'
    }
]);

export const quizModalColumns = (translate) => ([
    {
        key: 'QuestionText',
        name: translate('QuestionText'),
        fieldName: 'QuestionText',
        minWidth: 200,
        maxWidth: 220,
        isResizable: true,
        data: 'string',
        ariaLabel: 'Question Text'
    },
    {
        key: 'IsCorrect',
        name: translate('IsQuestionCorrectlyAnswered'),
        fieldName: 'IsCorrect',
        minWidth: 200,
        maxWidth: 220,
        isResizable: true,
        data: 'boolean',
        ariaLabel: 'Is Correctly Answered'
    },
    {
        key: 'QuestionWeightage',
        name: translate('QuestionWeightage'),
        fieldName: 'QuestionWeightage',
        minWidth: 200,
        maxWidth: 220,
        isResizable: true,
        data: 'number',
        ariaLabel: 'Question Weightage'
    }
]);