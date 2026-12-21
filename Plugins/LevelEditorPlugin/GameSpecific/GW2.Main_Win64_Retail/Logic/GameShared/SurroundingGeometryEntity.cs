using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SurroundingGeometryEntityData")]
	public class SurroundingGeometryEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SurroundingGeometry";

		public SurroundingGeometryEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

