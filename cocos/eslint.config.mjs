// ESLint for the game scripts, tests and tools: likely mistakes, and the house style (braces on their own line, one
// statement per line, names that say what they are). `npm run format` applies what can be applied automatically.
import js from '@eslint/js';
import globals from 'globals';
import tseslint from 'typescript-eslint';

// ESLint's own brace-style leaves TypeScript's interfaces and enums alone
const typeBraceStyle = {
    meta: { type: 'layout', fixable: 'whitespace', schema: [] },
    create(context)
    {
        const source = context.sourceCode;
        const check = node =>
        {
            const brace = source.getFirstToken(node, token => token.value === '{');
            const before = source.getTokenBefore(brace);
            if (before.loc.end.line !== brace.loc.start.line || node.loc.start.line === node.loc.end.line)
            {
                return;
            }

            const indent = source.lines[before.loc.start.line - 1].match(/^\s*/)[0];
            context.report({
                node,
                loc: brace.loc,
                message: 'Opening curly brace belongs on its own line.',
                fix: fixer => fixer.replaceTextRange([before.range[1], brace.range[0]], `\n${indent}`),
            });
        };
        return { TSInterfaceBody: check, TSEnumBody: check };
    },
};

const houseStyle = {
    'house/type-brace-style': 'error',
    'brace-style': ['error', 'allman', { allowSingleLine: true }],
    curly: ['error', 'all'],
    'id-length': ['error', { min: 2, properties: 'never', exceptions: ['_'] }],
    'max-statements-per-line': ['error', { max: 1 }],
    indent: ['error', 4, { SwitchCase: 1, ignoredNodes: ['PropertyDefinition', 'TSUnionType', 'TSIntersectionType'] }],
    'max-len': ['error', { code: 140, ignoreUrls: true }],
    quotes: ['error', 'single', { avoidEscape: true, allowTemplateLiterals: true }],
    semi: ['error', 'always'],
    'comma-dangle': ['error', 'always-multiline'],
    'no-trailing-spaces': 'error',
    'no-multiple-empty-lines': ['error', { max: 1, maxEOF: 0, maxBOF: 0 }],
    'eol-last': 'error',
    'space-infix-ops': 'error',
    'keyword-spacing': 'error',
    'arrow-spacing': 'error',
    'arrow-parens': ['error', 'as-needed'],
    'object-curly-spacing': ['error', 'always'],
    'comma-spacing': 'error',
};

export default tseslint.config(
    {
        ignores: ['library/', 'temp/', 'local/', 'build/', 'profiles/', 'node_modules/', 'native/', 'extensions/'],
    },
    js.configs.recommended,
    ...tseslint.configs.recommended,
    {
        plugins: { house: { rules: { 'type-brace-style': typeBraceStyle } } },
        rules: { ...houseStyle, eqeqeq: ['error', 'always'] },
    },
    {
        files: ['**/*.ts', '**/*.mts'],
        rules: {
            // components expose fields to the Cocos editor and are wired in the scene, so they are often assigned only there
            '@typescript-eslint/no-unused-vars': ['error', { argsIgnorePattern: '^_', varsIgnorePattern: '^_' }],
            '@typescript-eslint/consistent-type-imports': [
                'error',
                { fixStyle: 'inline-type-imports', prefer: 'type-imports', disallowTypeAnnotations: false },
            ],
            'no-console': ['warn', { allow: ['warn', 'error'] }],
        },
    },
    {
        // Cocos builds `[...value]` as `[].concat(value)`, which leaves strings, Sets and Maps whole
        files: ['assets/**/*.ts'],
        rules: {
            'no-restricted-syntax': [
                'error',
                { selector: 'ArrayExpression > SpreadElement', message: 'Use Array.from() or concat(), because Cocos builds spread differently.' },
            ],
        },
    },
    {
        files: ['tests/browser/**/*.js'],
        languageOptions: { globals: globals.browser },
    },
    {
        // node scripts
        files: ['tools/**/*.mjs', 'tests/**/*.ts', '*.mts', '*.mjs'],
        languageOptions: { globals: globals.node },
        rules: { 'no-console': 'off' },
    },
);
