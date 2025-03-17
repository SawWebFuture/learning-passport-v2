const path = require('path');
const createStyledComponentsTransformer = require('typescript-plugin-styled-components').default;
var ForkTsCheckerWebpackPlugin = require('fork-ts-checker-webpack-plugin');
const styledComponentsTransformer = createStyledComponentsTransformer();

module.exports = {
  entry: {
      app: ["./src/index.tsx"]
  },
  output: {
      path: path.resolve(__dirname, 'dist'),
      chunkFilename: '[name].chunk.js',
      filename: '[name].bundle.js',
      publicPath: '/Scripts/reactTeams/dist/'
  },

  // Enable sourcemaps for debugging webpack's output.
  devtool: "source-map",

  resolve: {
      // Add '.ts' and '.tsx' as resolvable extensions.
      extensions: [".ts", ".tsx", ".js", ".json"],
  },

  module: {
      strictExportPresence: true,
      rules: [
        {
            test: /\.js$/,
            loader: require.resolve('babel-loader'),
            exclude: /node_modules/,
            options: {
                compact: true
            }
        },
          // All files with a '.ts' or '.tsx' extension will be handled by 'awesome-typescript-loader'.
        { 
            test: /\.tsx?$/, 
            loader: "ts-loader",
            include: path.join(__dirname, "src"),
            options: {
                transpileOnly: true,
                getCustomTransformers: () => styledComponentsTransformer(),
            }
        },

        // All output '.js' files will have any sourcemaps re-processed by 'source-map-loader'.
        { enforce: "pre", test: /\.js$/, loader: "source-map-loader" },

        // Style Loader for css
        {
            test: /\.css$/,
            use: [
              { loader: "style-loader" },
              { loader: "css-loader" }
            ]
        },
        {
            test: /\.(gif|png|jpe?g|svg)$/i,
            use: [
              'file-loader',
              {
                loader: 'image-webpack-loader',
              },
            ],
        },
        {
            test: /\.(woff(2)?|ttf|eot|svg)(\?v=\d+\.\d+\.\d+)?$/,
            use: [{
                loader: 'file-loader',
                options: {
                    name: '[name].[ext]',
                    outputPath: 'fonts/'
                }
            }]
        }
      ]
  }
};