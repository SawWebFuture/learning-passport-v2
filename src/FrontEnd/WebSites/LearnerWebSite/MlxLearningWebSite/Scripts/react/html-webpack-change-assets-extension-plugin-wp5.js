const HtmlWebpackPlugin = require('html-webpack-plugin');
class HtmlWebpackChangeAssetsExtensionPlugin {
    constructor(options = {}) {
        this.options = { ...options };
    }

    apply(compiler) {
        compiler.hooks.compilation.tap('HtmlWebpackChangeAssetsExtensionPlugin', (compilation) => {
            var beforeGenerationHook;
            if (compilation.hooks.htmlWebpackPluginBeforeHtmlGeneration) {
                // HtmlWebpackPlugin 3
                var hooks = compilation.hooks;
                beforeGenerationHook = hooks.htmlWebpackPluginBeforeHtmlGeneration;
            }
            else if (HtmlWebpackPlugin.version >= 4) {
                // HtmlWebpackPlugin >= 4
                var hooks = HtmlWebpackPlugin.getHooks(compilation);
                beforeGenerationHook = hooks.beforeAssetTagGeneration;
            }
            
            beforeGenerationHook.tapAsync('HtmlWebpackChangeAssetsExtensionPlugin', function (data, cb) {
                // Skip if the plugin configuration didn't set `jsExtension`
                if (!data.plugin.options.jsExtension) {
                    return cb(null, data);
                }
                var jsExtension = data.plugin.options.jsExtension;
                var tempArray = data.assets.js;
                data.assets.js = tempArray.map(function (scriptFile) { return "" + scriptFile + jsExtension; });
                return cb(null, data);
            });
        });
    }
  }
  
  module.exports = HtmlWebpackChangeAssetsExtensionPlugin;
  