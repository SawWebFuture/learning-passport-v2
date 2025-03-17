import { DirectionalHint } from "office-ui-fabric-react/lib/Callout";
import * as React from "react";
import DOMPurify from 'dompurify';
import {
    ContentChangedPlugin,
    DoubleClickImagePlugin,
    FocusOutShell,
    ImageManager,
    ImageResize,
    InsertLinkStringKeys,
    LeanRooster,
    RoosterCommandBar,
    RoosterCommandBarPlugin,
    RoosterCommmandBarButtonKeys,
    TableResize,
    UndoWithImagePlugin,
    setAlignment,
    HtmlSanitizer,
    css,
    fromHtml,
    isNodeEmpty,
    getIconOnRenderDelegate,
    PasteImagePlugin
} from "../editor/roosterjs-react";
import { SanitizeHtmlOptions } from '../utilities/HtmlHelper.jsx';
import { FillInTheBlanksQuestionTypeId } from "../utilities/constants";

const DisableListWorkaround = true;

const PlaceholderImageClassName = "html-editor-img-placeholder";
const ExcludePlaceholderSelector = `:not(.${PlaceholderImageClassName})`;

export class TextEditor extends React.PureComponent {
    _leanRoosterRef = React.createRef();
    _commandBarRef = React.createRef();
    _editorRef = React.createRef();

    constructor(props) {
        super(props);

        const {  htmlContent, readonly, hidden, fullscreen, questionTypes } = props;
        this._viewState = { content: htmlContent, isDirty: true };        
        this._createAdditionalEditorPlugins();

        const viewState = this._viewState;       
        viewState.content = htmlContent;

        this.state = {
            readonly: !!readonly,
            hidden: !!hidden,
            fullscreen: !!fullscreen,
            questionTypes: questionTypes
        }

        this._initializeButtonOverrides();

        // Edit mode = 1
        // View mode = 2
        this.mode = 2;
    }

    render() {
        let { className, height } = this.props;
        
        return (
            <div
                className={css(
                    "html-editor",
                    className
                )}
                ref={this._editorRef}
            >
                {this._renderRoosterEditor()}
            </div>
        );
    }

    setContent(newContent) {
        // If the module is not loaded, just set the state, we will sanitize when the module has been loaded
        let content = '';
        if(this.props.questionTypes !== 3) {
            content = HtmlSanitizer.sanitizeHtml(newContent, SanitizeHtmlOptions);        
        } else {
            content = newContent;
        }
         
        if (this._tryUpdateState(content) && this._leanRoosterRef.current) {
            this._leanRoosterRef.current.reloadContent(true /* triggerContentChangedEvent */, false /* resetUndo */);
            const initialContent = this._leanRoosterRef.current.getContent();
            this._undoPlugin.reset(initialContent);
        }
    }

    get isDirty() {
        return this._viewState.isDirty;
    }

    get htmlContent() {
        return this._viewState.content;
    }

    focus() {
        if (this._leanRoosterRef.current) {
            this._leanRoosterRef.current.focus();
        }
    }

    selectAll() {
        if (this._leanRoosterRef.current) {
            this._leanRoosterRef.current.selectAll();
        }
    }

    flushChanges() {
        if (this._leanRoosterRef.current) {
            const content = this._leanRoosterRef.current.getContent();
            this._handleContentChanged(content);
        }
    }

    hasFocus() {
        return this._leanRoosterRef.current != null && this.mode === this.LeanRoosterModes.Edit;
    }

    setEnabled(enabled) {
        this.setState({ readonly: !enabled });
    }

    setVisible(visible) {
        this.setState({ hidden: !visible });
    }

    setFullScreen(fullscreen) {
        this.setState({ fullscreen });
    }

    get mode() {
        return this._leanRoosterRef.current ? this._leanRoosterRef.current.mode : undefined;
    }

    set mode(value) {
        if (this._leanRoosterRef.current && value) {
            this._leanRoosterRef.current.mode = value;
        }

        if (this.props.autoFocus) {
            this.focus();
        }
    }

    componentDidMount() {        
        if (this._leanRoosterRef.current) {
            this.mode = 2;
        }
    }

    componentWillUnmount() {
        const LeanRoosterContentDiv = this._leanRoosterContentDiv;
        if (LeanRoosterContentDiv) {
            this._leanRoosterContentDiv = null;
        }

        if (this._commandBarPlugin && this._commandBarRef.current) {
            this._commandBarPlugin.unregisterRoosterCommandBar(this._commandBarRef.current);
        }
    }

    componentDidUpdate(prevProps) {
        if (this.props.htmlContent !== prevProps.htmlContent) {
            this.setContent(this.props.htmlContent);
        }
    } 

    componentWillReceiveProps(props) {
        this.setState({ questionTypes: props.questionTypes });
        this._initializeButtonOverrides();
    }

    _renderRoosterEditor() {
        const { placeholder, ariaLabel, questionTypes, blankFieldCount, updateDeletedContent, handleQuestionTitleChange, blankValues, deleteNotification, pasteNotification } = this.props;
        return (
            <FocusOutShell
                className={css({"html-editor-wrapper": this._isEmpty(this._viewState.content)})}
                allowMouseDown={this._focusOutShellAllowMouseDown}
                onBlur={this._focusOutShellOnBlur}
                onFocus={this._focusOutShellOnFocus}
                shouldCallBlur={this._shouldCallBlur}
            >
                {(calloutClassName, calloutOnDismiss) => {
                    this._createPluginsWithCallout(calloutClassName, calloutOnDismiss);
                    return [
                        <LeanRooster 
                            key="rooster"
                            className={css("rooster-editor")}
                            viewState={this._viewState}
                            plugins={this._editorPlugins}
                            undo={this._undoPlugin}
                            ref={this._leanRoosterRef}
                            contentDivRef={this._leanRoosterContentDivOnRef}
                            readonly={this.state.readonly}
                            placeholder={placeholder}                            
                            hyperlinkToolTipCallback={this._hyperlinkToolTipCallback} 
                            handleQuestionTitleChange={this.handleQuestionTitleChange}  
                            updateDeletedContent={updateDeletedContent}                
                            aria-label={ariaLabel}
                            blankValues={blankValues}
                            deleteNotification={deleteNotification}
                            pasteNotification={pasteNotification}
                            numberOfblankFields={this.props.numberOfblankFields}
                            setBlankField={this.props.setBlankField}
                            setEditorContent={this.props.setEditorContent}
                            currentContent={this.props.currentContent}
                            questionTypes={questionTypes}
                        />,
                        <RoosterCommandBar 
                            key="cmd"
                            className="rooster-command-bar"
                            commandBarClassName="html-command-bar-base"
                            buttonOverrides={this._buttonOverrides}
                            roosterCommandBarPlugin={this._commandBarPlugin}
                            imageManager={this._imageManager}
                            calloutClassName={css("rooster-callout", calloutClassName)}                            
                            ref={this._commandBarRef}
                            disableListWorkaround={DisableListWorkaround}
                            overflowMenuProps={{ className: "rooster-command-bar-overflow"}}
                            ellipsisAriaLabel={"More Commands"}
                            questionTypes={questionTypes}
                            blankFieldCount ={blankFieldCount}   
                            handleQuestionTitleChange={handleQuestionTitleChange} 
                            tooltipDirectionHint={DirectionalHint.bottomCenter}
                            numberOfblankFields={this.props.numberOfblankFields}
                            setBlankField={this.props.setBlankField}
                            setEditorContent={this.props.setEditorContent}
                            currentContent={this.props.currentContent}
                        />
                    ];
                }}
            </FocusOutShell>
        );
    }

     _createPluginsWithCallout(calloutClassName, calloutOnDismiss) {
        const { translate } = this.props;
        if (!this._commandBarPlugin) {
            this._commandBarPlugin = new RoosterCommandBarPlugin({
                strings: {
                    [InsertLinkStringKeys.InsertButton]: translate('InsertLink_CamelCase'),
                    [InsertLinkStringKeys.CancelButton]: translate('Closesmall'),
                    [InsertLinkStringKeys.Title]: translate('Insertlink'),
                    [InsertLinkStringKeys.LinkFieldLabel]: translate('Url')
                },
                disableListWorkaround: DisableListWorkaround,
                calloutOnDismiss,
                calloutClassName
            });
            this._editorPlugins.push(this._commandBarPlugin);
        }
    }

    _initializeButtonOverrides() {
        const { translate } = this.props;
        const { questionTypes } = this.state;
        const keys = RoosterCommmandBarButtonKeys;
        this._buttonOverrides = [
            { key: keys.InsertBlankSpace, order: 0, exclude: questionTypes !== FillInTheBlanksQuestionTypeId},
            { key: keys.Bold, order: 0, role: 'menuitem'},
            { key: keys.Italic, order: 1, role: 'menuitem'},
            { key: keys.Underline, order: 2, role: 'menuitem'},
            { key: keys.BulletedList, order: 3, role: 'menuitem'},
            { key: keys.NumberedList, order: 4, role: 'menuitem'},
            { key: keys.Highlight, exclude: true },
            { key: keys.FontColor, exclude: true },
            { key: keys.Outdent, exclude: true },
            { key: keys.Indent, exclude: true },
            { key: keys.Strikethrough, exclude: true },
            { key: keys.Header, exclude: true },
            { key: keys.Code, exclude: true },
            { key: keys.ClearFormat, order: 5, role: 'menuitem'},
            { key: keys.InsertImage, order: 6, role: 'menuitem'},
            { key: keys.Link, order: 7, role: 'menuitem'},
            { key: keys.Unlink, order: 8, role: 'menuitem'},
            { 
                key: "Align-left", 
                name: translate('AlignLeft'),               
                iconProps: { iconName: "AlignLeft" },
                handleChange: (editor) => {
                    setAlignment(editor, 0)
                },
                onRender: getIconOnRenderDelegate(),
                tooltipDirectionHint: DirectionalHint.bottomCenter,
                role: 'menuitem'                           
            },                                                    
            { 
                key: "Align-center",
                name: translate('AlignCenter'),
                iconProps: { iconName: "AlignCenter" },
                handleChange: (editor) => {
                    setAlignment(editor, 1)
                },   
                onRender: getIconOnRenderDelegate(),
                tooltipHostProps: { directionalHint: 5},
                role: 'menuitem'   
            },                                                    
            { 
                key: "Align-right",
                name: translate('AlignRight'),
                iconProps: { iconName: "AlignRight" },
                handleChange: (editor) => {
                    setAlignment(editor, 2)
                },                 
                onRender: getIconOnRenderDelegate(),
                tooltipHostProps: { directionalHint: 5},
                role: 'menuitem'  
            }
        ];
    }

    _createAdditionalEditorPlugins() {     
        const { uploadImageManager: uploadImage } = this.props;

        this._imageManager = new ImageManager({
            uploadImage: uploadImage,
            placeholderImageClassName: PlaceholderImageClassName
        });
        this._undoPlugin = new UndoWithImagePlugin(this._imageManager);
        this._pasteImagePlugin = new PasteImagePlugin(this._imageManager);
        this._imageResizePlugin = new ImageResize(undefined, undefined, undefined, ExcludePlaceholderSelector);

        this._editorPlugins = [
            this._imageResizePlugin,
            new TableResize(),
            new ContentChangedPlugin(this.props.onChange),
            new DoubleClickImagePlugin(ExcludePlaceholderSelector),
            this._pasteImagePlugin
        ];
    }

    _tryUpdateState(newContent, isInitializing = false) {
        newContent = this._isEmpty(newContent) ? "" : newContent;
        const viewState = this._viewState;
        if (newContent !== viewState.content) {
            viewState.content = newContent;
            viewState.isDirty = true;

            return !isInitializing;
        }

        return false;
    }

    _isEmpty(html) {
        if (html === null || html.length === 0) {
            return true;
        }

        const tempNode = fromHtml(`<div>${html}</div>`, document)[0];
        return isNodeEmpty(tempNode, true);
    }

    _handleContentChanged = (content, isInitializing = false) => {
        if (this._tryUpdateState(content, isInitializing) && this.props.onChange) {
            this.props.onChange(event, content);
        }
    }

    _focusOutShellAllowMouseDown = (element) => {
        const isContentEditable = !!(this._leanRoosterContentDiv && this._leanRoosterContentDiv.contains(element));        
        return isContentEditable;
    }

    _focusOutShellOnFocus = (ev) => {
        if (this._commandBarRef.current) {
            this._commandBarPlugin.registerRoosterCommandBar(this._commandBarRef.current);
        }

        if(this._leanRoosterRef) {
            this.mode = 1; 
            this.props.updateSaveButtonState(false);
        }
    };

    _focusOutShellOnBlur = (ev) => {
        if (this.props.onBlur) {
            this.props.onBlur(ev);
        }

        if (this._leanRoosterRef) {
            this.mode = 2;
            this._imageResizePlugin.hideResizeHandle();
            this.props.checkQuestionEmpty(this._isEmpty(this._viewState.content))
        }
    };

    _shouldCallBlur = (nextTarget, shouldCallBlurDefault) => {
        return shouldCallBlurDefault(nextTarget);
    }

    _leanRoosterOnFocus = (ev) => {
        if (this._leanRoosterContentDiv) {
            const selection = window.getSelection();
            const range = document.createRange();
            range.selectNodeContents(this._leanRoosterContentDiv);
            range.collapse(false);
            selection.removeAllRanges();
            selection.addRange(range);
        }
    };

    _leanRoosterContentDivOnRef = (ref) => {
        this._leanRoosterContentDiv = ref;
    }

    _hyperlinkToolTipCallback = (href) => {
        return this.props.translate('FollowLinkLabel', { 0: '+', 1: href});
    };
}

