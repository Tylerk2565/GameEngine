#version 330 core

in vec3 vColor;
in vec2 vTextureCoord;
uniform sampler2D uTexture;

out vec4 FragColor;

void main() 
{
	FragColor = texture(uTexture, vTextureCoord);
}