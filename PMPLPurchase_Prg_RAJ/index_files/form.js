/*global Renegade, $, Is */
/**
 * Stores a collection of reusable utility methods for Forms.
 *
 * @class Renegade.util.form
 * @requires Renegade.util
 */
(function () {
    'use strict';

    var NumberUtil = Renegade.util.number,
        FormUtil;

    FormUtil = {

        /*
         * Returns a valid version of the passed value in Regional respecting format.
         * Strips any character other than the regional decimal symbol.
         *
         * @method _stripInvalid
         * @param value {Number|String} Value to validate.
         * @return {String} Value inclusive of regional decimal symbol, i.e. may be comma or dot.
         * @private
         */
        _stripInvalid: function (value) {
            var decimalSymbol,
                match;

            // @note: when dealing with Locale we should not use JavaScript methods like
            // .toLocaleString() we should always go through the Vend locale methods,
            // so we are consistent across the app rather than relying on the browser
            // language.

            // We are forcing the number output in all of our forms to display in english
            // This means that we do not currently use a locale-specific decimal symbol
            // @todo: Revert to Locale.getDecimalSymbol() when locale work on core has been done
            // decimalSymbol   = Locale.getDecimalSymbol();
            decimalSymbol = '.';

            match = new RegExp('[^0-9\\-\\' + decimalSymbol + ']+', 'g');

            // Ensure string.
            value = '' + value;

            // Replace invalid chars (i.e. strips any character that is not the decimal symbol)
            value = value.replace(match, '');

            // Returns a valid version of the passed value in Locale respecting format as a String.
            return value;
        },

        // @note WHEN USING WITH SYMFONY FORMS, ENSURE APPROPRIATE LOCALE SUPPORTING FORM ELEMENTS
        // ARE USED IF MAKING USE OF THESE UTILITIES.

        /**
         * Returns a valid version of the passed value from a DOM Node, for use with calculations.
         *
         * Basically strips any character other than the regional decimal symbol, then converts
         * the value to English number format and returns.
         *
         * Value may already be valid therefore simply returned, but all values accessed from
         * a DOM node should be processed through this utility.
         *
         * To display this value in Locale / regional respecting format use @setInputValue.
         *
         * @method validate
         * @param value {Number|String} To turn into a valid value. May already be valid.
         * @return {Number} Valid version of the passed value. If value is NaN, 0 will be returned,
         *                  Otherwise value with invalid characters stripped out will be returned.
         */
        validate: function (value) {
            var regionalValue;

            regionalValue = FormUtil._stripInvalid(value);
            // We are forcing the number output in all of our forms to display in english
            // This means that we do not currently convert from regional format
            // @todo: Revert to conversion from regional format when locale work on core has been done
            // value           = Locale.convertFromRegionalFormat(regionalValue);
            value = regionalValue;

            // Strip NaNs
            value = parseFloat(value);
            value = isNaN(value) ? 0 : value;

            // Returns value in English number format for use with calculations (not a String).
            return value;
        },

        /**
         * Sets passed value as value of passed input node, after rounding to specified number of decimal points
         * and truncate limit decimal points. As well as converting value into appropriate Locale / regional
         * format for display.
         *
         * When accessing this value again from DOM Node for use with calculations,
         * use @validate.
         *
         * @method setInputValue
         * @param node {Input Node} Input node to set the value of.
         * @param value {String|Number} Value to set as input node value.
         * @param [decimalPoints = 5] {Number} Number of decimal points to round the value to, before setting as
         *                                     node input value.
         * @param [truncateLimit = 2] {Number} Number of decimal point limit to truncate the lowest significant
         *                                     figure to, before setting as node input value.
         */
        setInputValue: function (node, value, decimalPoints, truncateLimit) {
            var regionalValue;

            decimalPoints = decimalPoints || 5;
            value = NumberUtil.roundAndFormatNumber(value, decimalPoints, truncateLimit);

            // Ensure conversion happens as the very last task before display.
            // regionalValue   = Locale.convertToRegionalFormat(value);
            // We are forcing the number output in all of our forms to display in English
            // This means that we do not currently convert to regional format
            // @todo: Revert to conversion to regional format when locale work on core has been done
            regionalValue = value;

            // Displays value in Regional number format.
            node.val(regionalValue);
        },

        // @todo roundValueForDisplay is doing exactly the same thing as setInputValue without setting the value
        // on the node. setInputValue might as well call out to roundValueForDisplay...

        /**
         * Validates, rounds and float parses the passed value.
         *
         * @method validateAndRoundValue
         * @param  {Number | String} value The value to validate, round and parse.
         * @param  {Number} decimalPoints The number of decimal points to round the value by.
         * @return {Number} The validated, rounded and parsed value.
         */
        validateAndRoundValue: function (value, decimalPoints) {
            var result;

            result = NumberUtil.roundNumber(FormUtil.validate(value), decimalPoints);

            return parseFloat(result);
        },

        /**
         * Rounds passed value to specified number of decimal points, or 2 by default.
         * As well as converting value into appropriate Locale / regional format for display.
         *
         * When accessing this value again from DOM Node for use with calculations,
         * use @validate.
         *
         * @method roundValueForDisplay
         * @param value {String|Number} Value to return rounded and in appropriate format for display.
         * @param [decimal_points = 2] {Number} Optional. Number of decimal points to round the value to,
         *                                      before setting as node input value.
         */
        roundValueForDisplay: function (value, decimal_points) {
            var regionalValue;

            decimal_points = decimal_points || 2;
            value = NumberUtil.roundNumber(value, decimal_points);

            // Ensure conversion happens as the very last task before display.
            // regionalValue   = Locale.convertToRegionalFormat(value);
            // We are forcing the number output in all of our forms to display in English
            // This means that we do not currently convert to regional format
            // @todo: Revert to conversion to regional format when locale work on core has been done
            regionalValue = value;

            return regionalValue;
        },

        /*
         * Formats the input value by the following criteria:
         *  - Defaults the value to 0 if passed an invalid value
         *  - Defaults the value to two decimal points, unless passed in the event data object
         *  - Default the truncation limit to two decimal points, unless passed in the event data object
         *
         * Handler for input blur event
         *
         * @method formatInputValue
         * @param event {Event} Blur event object.
         */
        formatInputValue: function (event) {
            var node = $(event.target),
                data = event.data,
                value = node.val(),
                decimalPoints,
                truncateLimit;

            if (data) {
                decimalPoints = data.decimalPoints;
                truncateLimit = data.truncateLimit;
            }

            // Ensures rounding
            FormUtil.setInputValue(node, FormUtil.validate(value), decimalPoints, truncateLimit);
        },

        /**
         * Focus the first field in the form that has no value.
         *
         * @method focusFirstEmptyField
         * @param form {Object}
         *      Node referencing the form containing the field to focus
         */
        focusFirstEmptyField: function (form) {
            var fields = form.find('input'),
                field,
                i,
                l;

            for (i = 0, l = fields.length; i < l; i = i + 1) {
                field = $(fields.get(i));

                if (!field.val()) {
                    field.focus();
                    break;
                }
            }
        },

        /**
         * Selects all text within an input (or textarea etc) with built in tablet support.
         *
         * i.e. same as input.select(); but also supports tablets (iOS in particular) which need special help.
         *
         * @method select
         * @param inputNode {Node}
         *      Input node (or textarea) to select all text within.
         */
        select: function (inputNode) {
            var inputElement = inputNode.get(0);

            // Standard select.
            inputNode.select();

            if (Is.iOS || Is.Android) {
                // Semi hack to select all text on iOS devices in particular.
                inputElement.setSelectionRange(0, 9999);
            }
        },

        /**
         * Type reveal labels appear when the related input has content in it (and the placeholder is no longer showing)
         *
         * Labels need to have the 'labelClass' option (defaults to 'form-label--type-reveal') to be included,
         * and will have the labelRevealedClass (defaults to 'form-label--type-revealed') applied to them when
         * they should be visible. The containerClass can also be customized (defaults to 'form-group').
         *
         * @constructor TypeRevealLabels
         * @param {Object} elements
         *        A jQuery wrapped collection of input elements
         *
         * @param {Object} [options]
         *        A collections of class name properties that will overwrite the default.
         *
         *        @param {String} [options.labelClass]
         *               The class to use for label selection
         *
         *        @param {String} [options.labelRevealedClass]
         *               The class to apply to labels that have the state of revealed
         *
         *        @param {String} [options.formGroup]
         *               The container class for both the input and label
         */
        typeRevealLabels: function (elements, options) {
            var TYPE_REVEAL_DATA_ATTR = 'form-label-type-revealed',
                config = {
                    labelClass: 'form-label--type-reveal',
                    labelRevealedClass: 'form-label--type-revealed',
                    containerClass: 'form-row-group'
                };


            /**
             * Find the Inputs associated label
             *
             * @private
             * @method _findLabel
             * @param  {Object} inputNode
             *         jQuery wrapped input to find the label of
             *
             * @return {Object|Boolean} Returns a jQuery wrapped label if found, otherwise false.
             */
            function _findLabel(inputNode) {
                var labelNode = inputNode.closest('.' + config.containerClass).find('.' + config.labelClass);

                return (labelNode.length) ? labelNode : false;
            }

            /**
             * Show the label of a given input.
             *
             * @private
             * @method _showLabel
             * @param  {Object} inputNode
             *         The associate input of the label to show.
             */
            function _showLabel(inputNode) {
                var labelNode = _findLabel(inputNode);

                if (labelNode) {
                    labelNode.addClass(config.labelRevealedClass);
                }
            }

            /**
             * Hide the label of a given input
             *
             * @private
             * @method _hideLabel
             * @param  {Object} inputNode
             *         The associate input of the label to hide.
             */
            function _hideLabel(inputNode) {
                var labelNode = _findLabel(inputNode);

                if (labelNode) {
                    labelNode.removeClass(config.labelRevealedClass);
                }
            }

            /**
             * Check whether a label should be visible for a given event target
             *
             * @private
             * @method _processTypeRevealLabel
             * @param  {Object} event
             *         The event trigger by typing in an input.
             */
            function _processTypeRevealLabel(event) {
                var inputNode = $(event.target),
                    value = inputNode.val(),
                    isRevealed = inputNode.data(TYPE_REVEAL_DATA_ATTR);

                if (isRevealed && !value.length) {
                    _hideLabel(inputNode);
                    inputNode.data(TYPE_REVEAL_DATA_ATTR, false);
                } else if (!isRevealed && value.length) {
                    _showLabel(inputNode);
                    inputNode.data(TYPE_REVEAL_DATA_ATTR, true);
                }
            }

            /**
             * Bind and trigger the process event for fields which have labels
             *
             * @private
             * @method _initialiseTypeRevealLabels
             * @param  {Object} elementNodes
             *         jQuery wrapped fields to bind to type reveal controller
             */
            function _initialiseTypeRevealLabels(elementNodes) {
                $.each(elementNodes, function (index, input) {
                    var inputNode = $(input),
                        labelNode = _findLabel(inputNode);

                    if (labelNode) {
                        // Bind the event handlers for revealing field labels
                        inputNode.bind('keyup type-reveal-label:initialise', _processTypeRevealLabel);
                        // Trigger the initialise event
                        inputNode.trigger('type-reveal-label:initialise');
                    }
                });
            }

            $.extend(config, options);
            _initialiseTypeRevealLabels(elements);
        }
    };

    Renegade.util.form = FormUtil;

}());
