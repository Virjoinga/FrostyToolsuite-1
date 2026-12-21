using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SaveGameLoadedEntityData")]
	public class SaveGameLoadedEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SaveGameLoaded";

		public SaveGameLoadedEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

