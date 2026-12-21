using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DynamicFireEntityData")]
	public class DynamicFireEntity : GameComponentEntity
	{
		public new dynamic Data => data;

		public DynamicFireEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

