'use strict';

// Small helpers that create UI nodes. Positions are measured from the middle of the parent.

const { TreeNode } = require('./nodeTree');

const color = (r, g, b, a = 255) => ({ __type__: 'cc.Color', r, g, b, a });
const size = (width, height) => ({ __type__: 'cc.Size', width, height });

const WHITE = color(255, 255, 255);
const GOLD = color(255, 209, 89);
const DISABLED = color(130, 130, 130);

const SIMPLE = 0;
const SLICED = 1;

/** Assets finds the uuids of pictures, sounds and scripts. */
class UiMaker
{
    constructor(assets)
    {
        this.assets = assets;
    }

    box(name, x, y, width, height)
    {
        const node = new TreeNode(name, x, y);
        node.addComponent('cc.UITransform', {
            _contentSize: size(width, height),
            _anchorPoint: { __type__: 'cc.Vec2', x: 0.5, y: 0.5 },
        });
        return node;
    }

    addSprite(node, picture, type, tint = WHITE)
    {
        return node.addComponent('cc.Sprite', {
            _color: tint,
            _spriteFrame: picture ? this.assets.picture(picture) : null,
            _type: type,
            _sizeMode: 0,
            _isTrimmedMode: false,
        });
    }

    image(name, x, y, width, height, picture, type, tint)
    {
        const node = this.box(name, x, y, width, height);
        this.addSprite(node, picture, type, tint);
        return node;
    }

    text(name, x, y, width, text, fontSize, tint = WHITE)
    {
        const node = this.box(name, x, y, width, fontSize * 1.3);
        const label = node.addComponent('cc.Label', {
            _color: tint,
            _string: text,
            _horizontalAlign: 1,
            _verticalAlign: 1,
            _actualFontSize: fontSize,
            _fontSize: fontSize,
            _fontFamily: 'Arial',
            _lineHeight: fontSize * 1.25,
            _overflow: 0,
            _enableWrapText: false,
            _isSystemFontUsed: true,
            _isBold: true,
        });
        return { node, label };
    }

    button(name, x, y, width, height, picture, type, text, fontSize)
    {
        const node = this.image(name, x, y, width, height, picture, type);
        const button = node.addComponent('cc.Button', {
            clickEvents: [],
            _interactable: true,
            _transition: 1,
            _normalColor: WHITE,
            _hoverColor: color(235, 235, 235),
            _pressedColor: color(190, 190, 190),
            _disabledColor: DISABLED,
            _duration: 0.1,
            _target: node,
        });
        if (text)
        {
            node.addChild(this.text('Text', 0, height * 0.03, width, text, fontSize).node);
        }
        return { node, button };
    }
}

module.exports = { UiMaker, color, SIMPLE, SLICED, WHITE, GOLD };
